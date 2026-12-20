#!/usr/bin/env bash
# Fail when a Linux shared library needs a newer glibc than the floor below.
#
# A library records, per imported symbol, the glibc version that symbol
# appeared in, and the loader refuses the whole library on a system older than
# the newest one it names. Which versions get recorded is decided by the
# machine that linked it, so a build on a newer runner image quietly raises
# what every user needs. That is how v0.1.9's linux-x64 library came to need
# glibc 2.43 when v0.1.8's toolchain produced 2.38: `ubuntu-latest` had moved
# on, and nothing ran the result on an older system before it shipped.
#
# readelf, not objdump: readelf reads any ELF, so an x86-64 machine can check
# the arm64 library too.
#
# Usage: check-glibc-floor.sh <shared library>...
set -euo pipefail

# The newest glibc a shipped library may need. 2.39 is Ubuntu 24.04, which is
# the base of the .NET 10 container images the evaluation service runs in and
# the system the Linux jobs in build-native.yml build on. Raising it drops
# every Linux system older than the release it names.
GLIBC_FLOOR="2.39"

if [ "$#" -eq 0 ]; then
    echo "usage: $0 <shared library>..." >&2
    exit 2
fi

status=0
for library in "$@"; do
    if [ ! -f "$library" ]; then
        echo "::error::$library does not exist"
        status=1
        continue
    fi

    versions=$(readelf --version-info --wide "$library" | grep -o 'GLIBC_[0-9][0-9.]*' || true)
    required=$(printf '%s\n' "$versions" | sed 's/^GLIBC_//' | sort -V -u | tail -n 1)
    if [ -z "$required" ]; then
        echo "::error::$library names no glibc version, so what it needs cannot be told"
        status=1
        continue
    fi

    newest=$(printf '%s\n%s\n' "$required" "$GLIBC_FLOOR" | sort -V | tail -n 1)
    if [ "$newest" != "$GLIBC_FLOOR" ]; then
        echo "::error::$library needs glibc $required, newer than the floor $GLIBC_FLOOR"
        status=1
    else
        echo "$library needs glibc $required (floor $GLIBC_FLOOR)"
    fi
done
exit "$status"
