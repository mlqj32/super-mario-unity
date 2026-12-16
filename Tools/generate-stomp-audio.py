"""Render the reference swim/stomp pulse as a small, dependency-free WAV.

Source: SMB2JReference/sm2main.asm, PlaySwimStomp and its envelope/table.
Models pulse 1's 50% duty, negative sweep and register writes. The analog
filters/initial APU phase are approximations, not a bit-exact NES capture.
Run from any directory with Python 3; the generated asset is committed.
"""
import array
import math
from pathlib import Path
import re
import sys
import wave

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "ThirdParty/SMB2JReference/sm2main.asm"
OUTPUT = ROOT / "Assets/Resources/Audio/Stomp.wav"
RATE = 44100
OVERSAMPLE = 8
CPU = 1789772.7272727273
FPS = 60.0988138974405


def table(source, label):
    block = source.split(label + ":", 1)[1].split("\n\n", 1)[0]
    return [int(x, 16) for x in re.findall(r"\$([0-9a-fA-F]{2})", block)]


def render():
    source = SOURCE.read_text(encoding="utf-8")
    envelope = table(source, "SwimStompEnvelopeData")
    frequencies = table(source, "FreqRegLookupTbl")
    assert len(envelope) == 14
    timer = ((frequencies[0x26] & 7) << 8) | frequencies[0x27]
    rate = RATE * OVERSAMPLE
    phase = 0.0
    next_sweep = 1 / 120
    sweep_divider = 0
    previous_frame = -1
    hp90 = hp440 = previous_input = previous_hp90 = lp = 0.0
    a90 = math.exp(-2 * math.pi * 90 / rate)
    a440 = math.exp(-2 * math.pi * 440 / rate)
    a14000 = 1 - math.exp(-2 * math.pi * 14000 / rate)
    samples = []
    total = 0.0
    for i in range(round((14 / FPS + .012) * RATE) * OVERSAMPLE):
        t = i / rate
        frame = int(t * FPS)
        if frame != previous_frame:
            if frame == 8:  # counter == 6: write $9e to timer low byte
                timer = (timer & 0x700) | 0x9E
            previous_frame = frame
        if t >= next_sweep:
            # $9c: enabled, divider 1, subtract, shift 4; pulse 1 adds -1.
            if sweep_divider == 0:
                timer -= (timer >> 4) + 1
                sweep_divider = 1
            else:
                sweep_divider -= 1
            next_sweep += 1 / 120
        phase = (phase + CPU / (16 * (timer + 1) * rate)) % 1
        volume = (envelope[13-frame] & 15) / 15 if frame < 14 else 0
        pulse = (1 if phase < .5 else -1) * volume
        hp90 = a90 * (hp90 + pulse - previous_input)
        previous_input = pulse
        hp440 = a440 * (hp440 + hp90 - previous_hp90)
        previous_hp90 = hp90
        lp += a14000 * (hp440 - lp)
        total += lp
        if i % OVERSAMPLE == OVERSAMPLE - 1:
            samples.append(total / OVERSAMPLE)
            total = 0.0
    # Match the existing effect assets' ~0.30 peak; never normalize to full scale.
    gain = .30 / max(abs(x) for x in samples)
    pcm = array.array("h", (round(x * gain * 32767) for x in samples))
    if sys.byteorder != "little":
        pcm.byteswap()
    with wave.open(str(OUTPUT), "wb") as output:
        output.setparams((1, 2, RATE, 0, "NONE", "not compressed"))
        output.writeframes(pcm.tobytes())
    print(f"Stomp.wav: {len(samples)} frames, {len(samples)/RATE:.3f}s, peak 0.30")


if __name__ == "__main__":
    render()
