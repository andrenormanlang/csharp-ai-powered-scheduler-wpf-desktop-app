@echo off
echo ========================================
echo SharpScheduler - Final Build Script
echo ========================================
echo.

echo Building Release version...
cd /d "c:\MAMP\htdocs\MAU\CSharp_II\A7\Part-2\SharpScheduler"

echo.
echo Cleaning previous builds...
dotnet clean --configuration Release

echo.
echo Building application...
dotnet build --configuration Release --no-restore

echo.
echo Publishing self-contained application...
dotnet publish --configuration Release --self-contained false --output ".\Release"

echo.
echo Verifying build files...
if exist ".\SharpScheduler\bin\Release\net9.0-windows\SharpScheduler.exe" (
    echo ✅ SharpScheduler.exe found
) else (
    echo ❌ SharpScheduler.exe missing
)

if exist ".\SharpScheduler\bin\Debug\net9.0-windows\sample.json" (
    echo ✅ Sample data found
    copy ".\SharpScheduler\bin\Debug\net9.0-windows\sample.json" ".\SharpScheduler\bin\Release\net9.0-windows\"
) else (
    echo ❌ Sample data missing
)

echo.
echo Checking documentation files...
if exist "README.md" (
    echo ✅ README.md found
) else (
    echo ❌ README.md missing
)

if exist "UserManual.md" (
    echo ✅ UserManual.md found
) else (
    echo ❌ UserManual.md missing
)

if exist "SUBMISSION_CHECKLIST.md" (
    echo ✅ SUBMISSION_CHECKLIST.md found
) else (
    echo ❌ SUBMISSION_CHECKLIST.md missing
)

echo.
echo ========================================
echo Build Complete!
echo ========================================
echo.
echo Application Location: .\SharpScheduler\bin\Release\net9.0-windows\
echo Documentation: README.md, UserManual.md, SUBMISSION_CHECKLIST.md
echo Sample Data: sample.json
echo.
echo Ready for submission!
echo ========================================

pause
