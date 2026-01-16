#!/bin/bash
PROJECT="OryExampleCli"
EMAIL="test-$(date +%s)@example.com"
PASSWORD="securePassword123!"

echo "1. Creating identity for $EMAIL..."
# Run create and capture output
OUTPUT=$(dotnet run --project $PROJECT -- create $EMAIL $PASSWORD)
echo "$OUTPUT"

# Extract ID (assuming format "Successfully created identity with ID: <guid>")
ID=$(echo "$OUTPUT" | grep "ID:" | awk '{print $NF}')

if [ -z "$ID" ]; then
  echo "Error: Failed to capture ID from output."
  exit 1
fi

echo "Captured ID: $ID"
echo ""

echo "2. Updating identity..."
# Update email trait
UPDATE_JSON='[{"op": "replace", "path": "/traits/email", "value": "updated-'$EMAIL'"}]'
dotnet run --project $PROJECT -- update $ID "$UPDATE_JSON"
echo ""

echo "3. Deleting identity..."
dotnet run --project $PROJECT -- delete $ID
echo ""
