# AmuseAI - Filters Removed & Custom Build

Bu proje [AmuseAI](https://github.com/TensorStack-AI/Amuse)'nin modifiye edilmiş, derlemesi kolaylaştırılmış bir versiyonudur. Orijinal projedeki bazı kapalı kaynak/bulunamayan bağımlılıklar ve sertifika/lisans sorunları, yerel çözümlerle aşılmıştır.

## 🚧 Karşılaşılan Sorunlar ve Çözümleri

Bu projeyi sıfırdan derlerken karşılaşılan kritik sorunlar ve uygulanan çözümler aşağıdadır:

### 1. MIGraphX NuGet Paketi Sorunu
*   **Sorun:** Orijinal proje `Microsoft.ML.OnnxRuntime.MIGraphX.Windows` adlı bir NuGet paketine bağımlıdır. Ancak bu paket genel NuGet depolarında (nuget.org veya ort-nightly) bulunamamaktadır veya versiyon uyuşmazlığı yaşanmaktadır.
*   **Çözüm:** 
    *   Sorunlu NuGet paketi referansı `.csproj` dosyasından kaldırıldı.
    *   MIGraphX desteğini sağlamak için gerekli olan `OrtMIGraphXProviderOptions` sınıfı ve extension metodu (`Amuse.UI/Extensions/OrtMIGraphXProviderOptions.cs`) manuel olarak projeye eklendi.
    *   Gerekli native DLL ve sürücüler (`migraphx.dll` vb.) mevcut bir Amuse kurulumundan veya yerel kaynaktan manuel olarak `bin` klasörüne kopyalanarak çözüm sağlandı.

### 2. Lisanslı Font Sorunu (Crash on Startup)
*   **Sorun:** Proje `FontAwesome Pro` fontlarını kullanmaktadır. Bu fontlar lisanslı olduğu için projede varsayılan olarak yoktur, ancak uygulama başlangıçta bu fontları yüklemeye çalışır. Dosyalar eksik veya bozuk olduğunda uygulama **açılmadan kapanır** (Silent Crash / XamlParseException).
*   **Çözüm:**
    *   `Amuse.UI\Fonts` klasörüne Windows'un standart `arial.ttf` fontu kopyalanarak ve isimleri beklenen font isimlerine (örn: `Brands-Regular-400.otf`) dönüştürülerek "sahte" fontlar oluşturuldu. Bu sayede uygulama çökmeden açılabilir hale getirildi (ikonlar görünmese de uygulama çalışır).

### 3. Eksik Pluginler (ContentFilter)
*   **Sorun:** Uygulama açılışta `Plugins\ContentFilter\ContentFilter.onnx` dosyasını arar. Bu dosya yoksa `FileNotFoundException` hatasıyla çöker.
*   **Çözüm:**
    *   Derleme sonrası `Plugins` klasörünün `bin` dizinine kopyalanması zorunlu hale getirildi.

---

## 🚀 Sıfırdan Derleme Kılavuzu (How to Build)

Projeyi kendi bilgisayarınızda sorunsuz derlemek için aşağıdaki adımları izleyin.

### Gereksinimler
*   .NET 8.0 SDK
*   Windows 10/11
*   (İsteğe Bağlı) Kurulu bir Amuse versiyonu (DLL ve Pluginleri oradan almak için en kolay yol).

### Adım 1: Depoyu Hazırlama
Projeyi klonlayın ve bağımlılıkları yükleyin:
```powershell
git clone https://github.com/KULLANICI_ADI/AmuseAI-Filters-Removed.git
cd AmuseAI-Filters-Removed
dotnet restore
```

### Adım 2: Fontları Ayarlama (Kritik!)
Uygulamanın açılırken çökmemesi için font klasörünü hazırlayın. Aşağıdaki PowerShell komutunu proje ana dizininde çalıştırın:

```powershell
# Amuse.UI\Fonts klasörünü oluşturur ve Arial fontunu kopyalar
$fontDir = "Amuse.UI\Fonts"
if (-not (Test-Path $fontDir)) { New-Item -ItemType Directory -Path $fontDir -Force }
$fontNames = @("Brands-Regular-400.otf", "Duotone-Solid-900.otf", "Light-300.otf", "Regular-400.otf", "Sharp-Light-300.otf", "Sharp-Regular-400.otf", "Sharp-Solid-900.otf", "Sharp-Thin-100.otf", "Solid-900.otf", "Thin-100.otf")
$srcFont = "C:\Windows\Fonts\arial.ttf"
foreach ($font in $fontNames) { Copy-Item $srcFont -Destination "$fontDir\$font" -Force }
```

### Adım 3: Derleme
Projeyi Release modunda derleyin:

```powershell
dotnet build Amuse.sln --configuration Release
```
*Not: Eğer `Microsoft.ML.OnnxRuntime.dll` erişim hatası alırsanız, açık olan tüm terminalleri/VS Code'u kapatıp yeniden açın veya bilgisayarı yeniden başlatın.*

### Adım 4: Derleme Sonrası Dosyaları Kopyalama
Derleme tamamlandıktan sonra, uygulamanın çalışması için gerekli DLL ve Pluginleri çıktı klasörüne kopyalamanız gerekir. Çıktı klasörü genellikle şurasıdır:
`Amuse.UI\bin\x64\Release\net8.0-windows10.0.17763.0\`

1.  **Pluginleri Kopyalayın:** Kurulu bir Amuse versiyonundaki `Plugins` klasörünü (veya elinizdeki yedeği) yukarıdaki çıktı klasörüne kopyalayın.
2.  **Native DLL'leri Kopyalayın:** `migraphx.dll`, `onnxruntime.dll` ve diğer AMD/DirectML bağımlılarını çıktı klasörüne kopyalayın.

### Adım 5: Çalıştırma
Artık çıktı klasöründeki `Amuse.exe` dosyasını çalıştırabilirsiniz.

---

## 🔧 Yapılan Kod Değişiklikleri

Bu repoda orijinal koda göre yapılan değişiklikler:
1.  **Amuse.UI.csproj:**
    *   `Microsoft.ML.OnnxRuntime.MIGraphX.Windows` paket referansı kaldırıldı.
2.  **Amuse.UI/Extensions/OrtMIGraphXProviderOptions.cs:**
    *   Dosya oluşturuldu. `OrtMIGraphXProviderOptions` sınıfı ve `AppendExecutionProvider_MIGraphX` metodu manuel olarak tanımlandı.
3.  **Amuse.UI/Services/DeviceService.cs:**
    *   MIGraphX koşullu derleme blokları (`#if MIGRAPHX_ENABLED`) temizlendi veya doğrudan yeni extension kullanacak şekilde uyarlandı.

---
**Not:** Bu proje, orijinal AmuseAI projesinin bir "custom build" versiyonudur ve resmi destek kapsamında değildir.
