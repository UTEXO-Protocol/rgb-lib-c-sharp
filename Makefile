BINDGEN_ROOT := $(CURDIR)/.build/csharp-bindgen
TARGET_DIR   := $(if $(CARGO_TARGET_DIR),$(CARGO_TARGET_DIR),$(CURDIR)/rgb-lib/bindings/uniffi/target)

OS   := $(shell uname -s)
ARCH := $(shell uname -m)

ifeq ($(OS),Darwin)
  LIB_NAME  := librgblibuniffi.dylib
  SMOKE_ENV := DYLD_LIBRARY_PATH=$(CURDIR)/lib
else ifneq (,$(filter MINGW% MSYS% CYGWIN%,$(OS)))
  LIB_NAME  := rgblibuniffi.dll
  SMOKE_ENV := PATH=$(CURDIR)/lib:$$PATH
else
  LIB_NAME  := librgblibuniffi.so
  SMOKE_ENV := LD_LIBRARY_PATH=$(CURDIR)/lib
endif

.PHONY: all build-lib install-bindgen generate build smoke-offline smoke-regtest regtest-start regtest-stop update-submodule clean

all: build-lib build

## Build the native library from the rgb-lib submodule
build-lib:
	@echo "==> Building rgb-lib uniffi ($(OS)/$(ARCH))..."
	cd rgb-lib/bindings/uniffi && CARGO_TARGET_DIR="$(TARGET_DIR)" cargo build --release --locked
	mkdir -p lib
	cp $(TARGET_DIR)/release/$(LIB_NAME) lib/
ifeq ($(OS),Darwin)
	install_name_tool -id @rpath/$(LIB_NAME) lib/$(LIB_NAME)
endif
	@echo "==> Native library ready: lib/$(LIB_NAME)"

## Install the C# generator matching the resolved UniFFI version
install-bindgen:
	bash scripts/install-csharp-bindgen.sh rgb-lib/bindings/uniffi "$(BINDGEN_ROOT)"

## Generate C# bindings from the UDL file
generate: install-bindgen
	@echo "==> Generating C# bindings..."
	mkdir -p src/RgbLib/generated
	"$(BINDGEN_ROOT)/bin/uniffi-bindgen-cs" rgb-lib/bindings/uniffi/src/rgb-lib.udl \
		--config src/RgbLib/uniffi.toml --out-dir src/RgbLib/generated --no-format
	@echo "==> Bindings ready: src/RgbLib/generated/rgb_lib.cs"

## Compile library and smoke test
build: generate
	dotnet build -c Release src/RgbLib/RgbLib.csproj
	dotnet build -c Release tests/RgbLib.Smoke/RgbLibSmoke.csproj

## Execute the offline smoke test (no wallet services)
smoke-offline: build-lib build
	$(SMOKE_ENV) dotnet run -c Release --no-build --project tests/RgbLib.Smoke -- offline

## Execute the regtest smoke test (requires regtest services)
smoke-regtest: build-lib build
	$(SMOKE_ENV) dotnet run -c Release --no-build --project tests/RgbLib.Smoke -- regtest

regtest-start:
	rgb-lib/tests/regtest.sh prepare_bindings_examples_environment

regtest-stop:
	rgb-lib/tests/regtest.sh stop_services

## Update the submodule to latest upstream
update-submodule:
	git submodule update --remote rgb-lib
	@echo "==> Submodule updated to: $$(git -C rgb-lib rev-parse --short HEAD)"

clean:
	rm -rf lib src/RgbLib/bin src/RgbLib/obj tests/RgbLib.Smoke/bin tests/RgbLib.Smoke/obj .build
