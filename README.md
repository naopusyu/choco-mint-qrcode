# choco-mint-qrcode

URLをチョコレート色とミント色のQRコードに変換する、C#製のコマンドラインツールです。

![チョコレート色とミント色のQRコードの出力例](examples/choco-mint.png)

## 動作環境

.NET SDK 10.0.100以降が必要です。  
SDKが入っていない場合は、Microsoftの公式ページからお使いのOSに合った.NET SDKをインストールしてください。  
[.NETのダウンロード](https://dotnet.microsoft.com/ja-jp/download)

ターミナルで次のコマンドを実行し、必要なバージョンのSDKが一覧に表示されることを確認します。

```sh
dotnet --list-sdks
```

C#のファイルベースアプリとして実行でき、依存パッケージの`QRCoder`（バージョン1.10.0）は実行時に自動で復元されます。  
[Microsoft Learnのファイルベースアプリ解説](https://learn.microsoft.com/ja-jp/dotnet/core/sdk/file-based-apps)

## 使い方

リポジトリのルートで、QRコードにしたいURLを指定して実行します。

```sh
dotnet run choco-mint-qrcode.cs -- "https://example.com"
```

画像の目安サイズをピクセル単位で指定するには、URLの後に`800`のような正の整数を渡します。

```sh
dotnet run choco-mint-qrcode.cs -- "https://example.com" 800
```

サイズを省略すると、500pxが目安になります。  
QRコードの各マスを整数ピクセルで描画するため、実際の一辺の長さは指定値から前後することがあります。

画像は実行したディレクトリに`choco-mint.png`として保存されます。  
なお、同名ファイルがある場合は上書きされます。

## 出力仕様

| 項目 | 値 |
| --- | --- |
| 画像形式 | PNG |
| QRコードの色 | チョコレート `#573A2D` |
| 背景色 | ミント `#98DFC3` |
| 誤り訂正レベル | Q |

## ライセンス

[MIT License](LICENSE)
