@echo off
setlocal
chcp 65001 >nul
title 超级马里奥Toy选关版
echo 正在启动网页游戏。请保留此窗口，关闭窗口会停止本地试玩。
echo 发布到 B站时，请上传 Builds\超级马里奥Toy选关版.zip。
where python >nul 2>nul
if errorlevel 1 (
  echo 未找到 Python。请安装 Python 3 后重试。
  pause
  exit /b 1
)
python "%~dp0Tools\serve-toy.py" --port 0 --open
if errorlevel 1 pause
