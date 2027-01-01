# BudouXSharp

An unofficial .NET port of [BudouX](https://github.com/google/budoux), the line break organizer made by Google.
It splits a sentence into phrases, so that lines are not broken in the middle of a word.
This is not an official Google product.

[日本語](#日本語)

## Usage

```sh
dotnet add package BudouXSharp
```

```csharp
using BudouX;

IReadOnlyList<string> phrases = Parser.Japanese.Parse("今日は天気です。");
// "今日は", "天気です。"
```

| Language | Parser |
|---|---|
| Japanese | `Parser.Japanese` |
| Simplified Chinese | `Parser.SimplifiedChinese` |
| Traditional Chinese | `Parser.TraditionalChinese` |
| Thai | `Parser.Thai` |

- The boundaries are the same as those of the parser of BudouX 0.11.0. Processing of HTML and custom models are not included.
- .NET 10 or later is required. It is the only version of .NET under long-term support as of January 2027.

## Development

BudouX is a submodule in `third_party/budoux`. The build converts its models into C# tables, so no table is kept in this repository.

```sh
git clone --recurse-submodules <URL of this repository>
dotnet test
```

To update BudouX, move the submodule to a new release, run the tests, and update the version in this file.
`tests/BudouX.Tests/game-ja.tsv` holds phrases recorded from BudouX. Update it if the new models split them differently.

The names of the package, the assembly and the repository come from `LibraryName` in `Directory.Build.props`.
This file also contains the name.

## License

[Apache License 2.0](LICENSE). The parser and the models come from BudouX, Copyright 2021 Google LLC. See [NOTICE](NOTICE).

## 日本語

Google の [BudouX](https://github.com/google/budoux) を .NET に移植した、非公式のライブラリです。Google の公式の製品ではありません。
文を文節に分けるので、言葉の途中で行が変わるのを防げます。日本語、中国語（簡体字、繁体字）、タイ語に対応しています。
