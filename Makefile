.PHONY: build test format format-check check

build:
	dotnet build

test:
	dotnet test

format:
	dotnet csharpier format src tests

format-check:
	dotnet csharpier check src tests

check: format-check build test
