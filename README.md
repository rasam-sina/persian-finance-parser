# Persian Finance Parser

Extract structured fields from short Persian payment messages using deterministic C# rules. Select any result to highlight the original span, including text containing right-to-left script and mixed digits.

![Persian text beside normalized Iranian rial amounts, a bank name and a tracking reference](docs/demo.png)

[Mobile preview](docs/mobile.png) · [C# source](src/) · [Tests](tests/) · [CI workflow](.github/workflows/test.yml)

## Run locally

Install the **.NET 10 SDK**. The browser UI uses plain HTML, CSS and JavaScript. No database, credentials or separate frontend build is required.

```sh
git clone https://github.com/rasam-sina/persian-finance-parser.git
cd persian-finance-parser
dotnet run --project src -- --urls http://127.0.0.1:5213
```

Open [the local demo](http://127.0.0.1:5213) in your browser. The app keeps no saved sessions.

## Try it

Select **Transfer** or enter this fictional example.

> مبلغ ۲۵۰٬۰۰۰ تومان از بانک نمونه واریز شد. کد پیگیری ۰۰۴۲

| Field | Source | Normalized value |
| --- | --- | --- |
| Amount in rials | ۲۵۰٬۰۰۰ تومان | 2,500,000 |
| Bank | بانک نمونه | نمونه |
| Reference | ۰۰۴۲ | 0042 |

Choose **Two amounts** to see how the parser exposes ambiguity. Select **Arabic digits** to compare numeral systems.

## How it works

[PaymentParser.cs](src/PaymentParser.cs) maps Arabic and Persian numerals to ASCII and normalizes selected letter forms and separators. Each replacement preserves UTF-16 length, so the browser can reuse C# offsets with `setSelectionRange`.

[POST /parse](src/Program.cs) accepts a JSON object with a `text` field. Each entity has a kind, normalized value, zero-based start and length. Results follow source order. A repeated kind sets `ambiguous` to true.

Tests include malformed thousands grouping, explicit units, leading zeros and a supplementary Unicode character before a match.

## Run the tests

```sh
dotnet test tests --configuration Release
```

The xUnit suite uses synthetic inputs and runs without a server. The first restore downloads test packages from NuGet.

## Scope

Use invented messages only. The parser supports whole amounts with explicit rial or toman units, a small bank vocabulary and labeled numeric references. It does not verify identities or determine whether a transfer occurred. No remote model or account access is required.

## Usage

Published for portfolio review and local evaluation. See [LICENSE](LICENSE) for terms.
