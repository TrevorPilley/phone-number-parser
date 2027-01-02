#!/bin/sh

git submodule update --recursive --remote

dotnet run --project utilities/phone-number-utilities-datagenerator/src/PhoneNumbers.Utilities.DataGenerator/PhoneNumbers.Utilities.DataGenerator.csproj --dataFilePath src/PhoneNumbers/DataFiles

dotnet clean --verbosity minimal
