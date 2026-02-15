#!/bin/bash

# Script to run all tests with code coverage
# Usage: ./run-tests.sh

set -e

echo "============================================"
echo "Running CycleStore Test Suite"
echo "============================================"
echo ""

# Colors for output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Clean previous test results
echo -e "${YELLOW}Cleaning previous test results...${NC}"
rm -rf TestResults
rm -rf coverage

# Build solution
echo -e "${YELLOW}Building solution...${NC}"
dotnet build CycleStore.sln --configuration Debug

# Run Domain Tests
echo -e "${GREEN}Running Domain Tests...${NC}"
dotnet test CycleStore.Domain.Tests/CycleStore.Domain.Tests.csproj \
  --configuration Debug \
  --no-build \
  --verbosity normal \
  --logger "console;verbosity=normal" \
  --collect:"XPlat Code Coverage" \
  --results-directory ./TestResults/Domain \
  --settings coverlet.runsettings

# Run Application Tests
echo -e "${GREEN}Running Application Tests...${NC}"
dotnet test CycleStore.Application.Tests/CycleStore.Application.Tests.csproj \
  --configuration Debug \
  --no-build \
  --verbosity normal \
  --logger "console;verbosity=normal" \
  --collect:"XPlat Code Coverage" \
  --results-directory ./TestResults/Application \
  --settings coverlet.runsettings

# Run Infrastructure Tests
echo -e "${GREEN}Running Infrastructure Tests...${NC}"
dotnet test CycleStore.Infrastructure.Tests/CycleStore.Infrastructure.Tests.csproj \
  --configuration Debug \
  --no-build \
  --verbosity normal \
  --logger "console;verbosity=normal" \
  --collect:"XPlat Code Coverage" \
  --results-directory ./TestResults/Infrastructure \
  --settings coverlet.runsettings

# Run Web Tests
echo -e "${GREEN}Running Web API Integration Tests...${NC}"
dotnet test CycleStore.Web.Tests/CycleStore.Web.Tests.csproj \
  --configuration Debug \
  --no-build \
  --verbosity normal \
  --logger "console;verbosity=normal" \
  --collect:"XPlat Code Coverage" \
  --results-directory ./TestResults/Web \
  --settings coverlet.runsettings

echo ""
echo -e "${GREEN}============================================${NC}"
echo -e "${GREEN}All tests completed successfully!${NC}"
echo -e "${GREEN}============================================${NC}"
echo ""
echo "Code coverage reports generated in ./TestResults/"
echo ""
echo "To view coverage summary, install reportgenerator:"
echo "  dotnet tool install -g dotnet-reportgenerator-globaltool"
echo ""
echo "Then generate HTML report:"
echo "  reportgenerator -reports:**/coverage.cobertura.xml -targetdir:./coverage -reporttypes:Html"
