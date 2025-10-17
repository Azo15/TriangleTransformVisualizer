# TriangleTransformVisualizer

Bu uygulama, 2D koordinat sistemi üzerinde bir üçgenin **matris çarpımıyla döndürülmesini** görselleştirir. Uygulama, belirli noktalar etrafında saat yönünde ve saat yönünün tersinde yapılan dönüşümleri gösterir.

## Özellikler
- Orijinal üçgen ve döndürülmüş üçgenin ekranda görüntülenmesi
- Döndürme işlemlerinde kullanılan merkez noktaların gösterimi (P₁ ve P₂)
- Üçgen köşelerinin isimlendirilmesi (A, B, C ve A', B', C')
- Koordinat eksenlerinin ve ok başlarının çizimi
- Y ekseni tersleme ve harflerin doğru yönde görünmesini sağlayan çizim düzeltmeleri

## Kullanım
1. Uygulamayı Visual Studio ile açın.
2. `Form1.cs` dosyasını derleyin ve çalıştırın.
3. Ekranda üçgenin orijinal ve döndürülmüş hâlleri, köşe isimleri ve merkez noktalar görünecektir.

## Teknik Bilgiler
- C# ile Windows Forms kullanılmıştır.
- `PointF` dizileri ile üçgenin noktaları tanımlanmıştır.
- `RotateMatrix` fonksiyonu ile 2D dönüşüm matrisi hesaplanmıştır.
- Harflerin ters çıkmaması için `Graphics.ResetTransform()` ve koordinat düzeltmeleri uygulanmıştır.

## Yazar
**Azo İsmail** – Öğrenci Numarası: 5230505081

