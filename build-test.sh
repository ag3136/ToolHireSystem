#!/bin/bash
cd ToolHireSystem
timeout 120 dotnet build --configuration Release --verbosity minimal 2>&1 | tee build.log
echo "Exit code: $?"
