#:package QRCoder@1.10.0

using QRCoder;

// ログ出力用のカラー
const string mintColor = "\x1b[38;2;152;223;195m";
const string reset = "\x1b[0m";

// コマンドライン引数の確認
if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run Program.cs -- <URL> [size]");
    return;
}

// 設定
string url = args[0];
int size = 500;

if (args.Length > 1 &&
    (!int.TryParse(args[1], out size) || size <= 0))
{
    Console.WriteLine("[ERROR] Invalid image size.");
    return;
}

const string output = "choco-mint.png";
const QRCodeGenerator.ECCLevel eccLevel =
    QRCodeGenerator.ECCLevel.Q;

// チョコミントカラー
byte[] chocolate = [0x57, 0x3A, 0x2D];
byte[] mint = [0x98, 0xDF, 0xC3];

// タイトル
Console.WriteLine(
    $"{mintColor}🍫 Choco Mint QR Code Generator 🌿{reset}"
);
Console.WriteLine(new string('-', 40));

// QRコードのデータを生成
Log("INFO", "Generating QR code...");

using var data = QRCodeGenerator.GenerateQrCode(url, eccLevel);

// モジュール数と画像サイズを計算
int moduleCount = data.ModuleMatrix.Count;
int moduleSize = Math.Max(1, size / moduleCount);
int imageSize = moduleCount * moduleSize;

Console.WriteLine($"  URL         : {url}");
Console.WriteLine($"  ECC Level   : {eccLevel}");
Console.WriteLine($"  Modules     : {moduleCount}");
Console.WriteLine($"  Module Size : {moduleSize}px");
Console.WriteLine($"  Target Size : {size}px");
Console.WriteLine($"  Image Size  : {imageSize} x {imageSize}px");
Console.WriteLine($"  Chocolate   : #{Convert.ToHexString(chocolate)}");
Console.WriteLine($"  Mint        : #{Convert.ToHexString(mint)}");

// PNG画像を生成
Log("INFO", "Rendering PNG image...");

using var qrCode = new PngByteQRCode(data);
var png = qrCode.GetGraphic(moduleSize, chocolate, mint);

// ファイルに保存
Log("INFO", $"Saving {output}...");
File.WriteAllBytes(output, png);

// 完了
Console.WriteLine(new string('-', 40));
Log("SUCCESS", "QR code generated!");

Console.WriteLine($"  Output    : {output}");
Console.WriteLine($"  File Size : {png.Length:N0} bytes");

// ログ出力
void Log(string level, string message)
{
    Console.WriteLine($"{mintColor}[{level}]{reset} {message}");
}
