@echo off
setlocal
cd /d "%~dp0"
if not exist dist mkdir dist
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:dist\Sightline.exe /reference:System.Drawing.dll /reference:System.Windows.Forms.dll Sightline.cs
if errorlevel 1 exit /b 1
start "" /wait "dist\Sightline.exe" --test
exit /b %errorlevel%
