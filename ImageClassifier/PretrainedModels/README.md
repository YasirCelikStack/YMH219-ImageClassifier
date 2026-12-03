# Önceden Eğitilmiş Model (Genel Tanıma Modu)

| Dosya | Açıklama |
|---|---|
| `mobilenetv2-12.onnx` | ImageNet (1000 sınıf) üzerinde eğitilmiş MobileNetV2, ONNX biçiminde (13,9 MB) |
| `imagenet_labels.txt` | 1000 sınıfın adları; satır sırası = modelin çıktı sırası |

- Kaynak: [ONNX Model Zoo](https://github.com/onnx/models/tree/main/validated/vision/classification/mobilenet) — Apache License 2.0
- SHA-256: `c0c3f76d93fa3fd6580652a45618618a220fced18babf65774ed169de0432ad5`
- Giriş: `input` — float, 1×3×224×224 (RGB, [0,1] aralığı, ImageNet ortalama/sapma ile normalize)
- Çıkış: `output` — 1000 ham skor (logit); uygulama softmax ile olasılığa çevirir.

Bu model bu projede **eğitilmedi**; ML.NET'in `ApplyOnnxModel` dönüşümüyle **tüketilir**.
Ödevin eğitim şartı, çiçek modeli (`Dataset/` ile kodla eğitilen) ile karşılanır.
