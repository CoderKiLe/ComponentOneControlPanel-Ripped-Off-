@echo off
chcp 65001
set "vsdir=%~1"
"%vsdir%\vswhere.exe" -legacy -prerelease -format json >"%vsdir%\vsdetails.txt"