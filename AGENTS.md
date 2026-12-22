# Phone Number Parser repository guidance

## Project overview

- This repository contains a C# library that parses phone numbers and exposes
  geographic, mobile, and non-geographic number details.
- The library is in `src/PhoneNumbers`.
- Tests are in `test/PhoneNumbers.Tests` and
  `test/PhoneNumbers.Data.Tests`.
- The solution is `PhoneNumbers.slnx`.

## C# and style requirements

- Use the latest C# language features supported by the repository. The project
  files currently set `LangVersion` to `15.0`; do not lower the language
  version when adding code.
- Follow `.editorconfig` for formatting and naming. In particular:
  - use file-scoped namespaces;
  - use four spaces and a final newline;
  - use `var` where the type is apparent or built-in;
  - use PascalCase for constants;
  - prefix private/internal fields with `_`;
  - prefix private/internal static fields with `s_`;
  - use expression-bodied members where preferred by the existing style.
- Preserve nullable annotations and existing analyzer conventions. The library
  enables nullable reference types and all analyzers.
- Prefer the repository's existing patterns and helpers over introducing a
  new abstraction. Keep changes focused and avoid unrelated refactoring.

## Country definitions

- `CountryInfo` is the shared country model.
- Country implementations are in `src/PhoneNumbers/CountryInfo_{continent}.cs`,
  where the continent is `Africa`, `Asia`, `Europe`, `NorthAmerica`,
  `Oceania`, or `SouthAmerica`.
- Add a country to the appropriate continent file and follow the existing
  property ordering and initialization style.
- Set the ISO3166 alpha-2 and alpha-3 codes, calling code, continent, names,
  NSN lengths, and any applicable NDC lengths, trunk prefix, international call
  prefix, local-dialling support, memberships, and format provider.
- Declare `NdcLengths` in descending length order because the default parser
  tries the longest NDC first.
- Use `ComplexPhoneNumberFormatProvider` by default. Use
  `SimplePhoneNumberFormatProvider` only when its convention applies; add a
  country-specific provider only when neither built-in provider is sufficient.
- Add focused `CountryInfo` tests in
  `test/PhoneNumbers.Tests/CountryInfo_{Continent}_Tests.cs` and formatting
  tests in the corresponding `CountryInfo_{Continent}_ToString_Tests.cs`.

## Country data files

- A data file belongs in `src/PhoneNumbers/DataFiles`.
- Name it with the country's ISO3166 alpha-2 code, for example `GB.txt`.
- The file is pipe-delimited and uses exactly this column order:

  `Kind|NationalDestinationCodeRanges|GeographicalArea|SubscriberNumberRanges|Hints`

- `Kind` is:
  - `G` for a geographically assigned number;
  - `M` for a mobile number;
  - `N` for a non-geographically assigned number.
- National destination code and subscriber number ranges can be a single value
  (`NNNN`) or a range (`NNNN-NNNN`), and comma-separated combinations are
  supported.
- `GeographicalArea` is the local-language Latin name where applicable,
  otherwise the English name.
- Subscriber number ranges must be split by length when a numbering plan has
  variable-length subscriber numbers with a common prefix. For example,
  `260000-269999,2600000-2699999` represents 6- and 7-digit ranges
  separately.
- `Hints` is optional and may contain comma-separated values:
  - `D`: domestic-only non-geographic number;
  - `F`: freephone;
  - `M`: machine-to-machine;
  - `N`: national-dialling-only geographic number;
  - `P`: pager;
  - `R`: premium-rate;
  - `S`: shared-cost;
  - `V`: virtual mobile number;
  - `W`: no-trunk-prefix-only non-geographic number.
- Lines beginning with `#` are comments.
- Data files are embedded resources through `PhoneNumbers.csproj`; do not add
  them to a separate resource manifest.

## Parsing and tests

- Use `DefaultPhoneNumberParser` when the data file can be parsed by it.
- Add a custom `{Iso3166Alpha2Code}PhoneNumberParser` only when the country
  needs more complex NDC determination or the default parser is not
  performant enough.
- Test a single phone number, typically for the telephone regulator in the relevant country,
  plus the country code assignment in `PhoneNumber_Parse_{Continent}_Tests.cs`.
- Do not create any tests within PhoneNumbers.Data.Tests, these are generated from the data file
  by a separate project which can be invoked via `sh.testgen.sh`
- Keep data-file tests and parser tests aligned with the published numbering
  plan represented by the file.

## Validation

- Run the smallest relevant test project or filter first.
- For the primary test project:

  `dotnet test test/PhoneNumbers.Tests/PhoneNumbers.Tests.csproj --framework net11.0`

- For data-file validation:

  `dotnet test test/PhoneNumbers.Data.Tests/PhoneNumbers.Data.Tests.csproj --framework net11.0`

- Run a solution build or the full test suite when changes affect shared parsing,
  country metadata, data loading, or multiple countries:

  `dotnet test PhoneNumbers.slnx --framework net11.0`

- Ensure the repository's C# 15 / .NET 11 SDK is installed before validation.
