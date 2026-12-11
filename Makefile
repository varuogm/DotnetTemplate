SLN := EmployeeLearning.slnx
WEBAPI := src/EmployeeLearning.WebApi

.PHONY: build run clean db-init test

build:
	dotnet build $(SLN)

run:
	dotnet run --project $(WEBAPI)

clean:
	dotnet clean $(SLN)

db-init:
	dotnet run --project $(WEBAPI) -- --db-init

test: build
	@echo "No test projects yet; build-only check."