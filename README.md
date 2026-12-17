# XamDataChart 軸ラベルの表示位置を変更する

XamDataChart で、軸ラベルの表示位置を変えるサンプルです。
軸の `LabelSettings` に `AxisLabelSettings` を指定し、`Location` プロパティで表示位置を決めます。
X 軸のラベルはチャートの上 (`OutsideTop`)、Y 軸のラベルはチャートの右 (`OutsideRight`) に表示しています。

詳しい解説は、KB 記事「[XamDataChart 軸ラベルの表示位置を変更する](https://kb.jp.infragistics.com/?p=1195)」を参照してください。

## ポイント

- [MainWindow.xaml](XamDataChart_AxisLabelLocation/MainWindow.xaml): `CategoryXAxis` と `NumericYAxis` の `LabelSettings` で、`AxisLabelSettings` の `Location` と `Extent` を設定しています。
- [SimpleDataCollection.cs](XamDataChart_AxisLabelLocation/SimpleDataCollection.cs): チャートに表示するデータのコレクションです。

## 実行方法

Visual Studio でソリューション `XamDataChart_AxisLabelLocation.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics WPF 19.1 のアセンブリ (`InfragisticsWPF4.Controls.Charts.XamDataChart.v19.1`, `InfragisticsWPF4.DataVisualization.v19.1`, `InfragisticsWPF4.v19.1`) を参照しています。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
