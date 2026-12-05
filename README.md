# 🌸 Çiçekçi Otomasyon Sistemi

C#, Windows Forms, Entity Framework ve Microsoft SQL Server kullanılarak geliştirilmiş masaüstü tabanlı bir Çiçekçi Otomasyon Sistemi projesidir. Uygulama, bir çiçekçinin müşteri bilgilerini, çiçek ürünlerini, siparişlerini ve teslimat süreçlerini kolayca yönetebilmesi amacıyla geliştirilmiştir.

## 📌 Proje Hakkında

Çiçekçi Otomasyon Sistemi, bir çiçekçinin temel işletme süreçlerini tek bir platform üzerinden yönetmesini sağlamaktadır.

Uygulama üzerinden müşteri kayıtları yönetilebilir, yeni çiçek ürünleri eklenebilir, ürün bilgileri güncellenebilir, müşteri siparişleri oluşturulabilir ve sipariş tutarları otomatik olarak hesaplanabilir.

Ayrıca siparişlerin teslimat durumları takip edilebilir ve müşteri bazlı satış istatistikleri görüntülenebilir.

Projenin veritabanı işlemlerinde Entity Framework 6 kullanılmıştır. Müşteri, ürün ve sipariş bilgileri model tabanlı bir yapı üzerinden yönetilmektedir.

## ✨ Özellikler

- **Müşteri Yönetimi:** Müşteri kayıtlarının eklenmesi, listelenmesi, güncellenmesi ve silinmesi.
- **Ürün Yönetimi:** Çiçek ürünlerinin isim ve fiyat bilgilerinin yönetilmesi.
- **Sipariş Yönetimi:** Müşterilere ait siparişlerin oluşturulması ve listelenmesi.
- **Otomatik Fiyat Hesaplama:** Ürün fiyatı ve sipariş adedine göre toplam tutarın otomatik hesaplanması.
- **Sipariş Tarihi Takibi:** Oluşturulan siparişlerin tarih bilgilerinin kaydedilmesi.
- **Teslimat Durumu Takibi:** Hazırlanıyor, Yolda ve Teslim Edildi gibi sipariş durumlarının takip edilmesi.
- **Satış İstatistikleri:** En fazla sipariş veren ve toplam alışveriş tutarı en yüksek olan müşterilerin belirlenmesi.
- **Veritabanı Entegrasyonu:** SQL Server ve Entity Framework kullanılarak verilerin saklanması ve yönetilmesi.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama geliştirme dili |
| .NET Framework 4.8 | Uygulama altyapısı |
| Windows Forms | Masaüstü kullanıcı arayüzü |
| Microsoft SQL Server | Veritabanı yönetimi |
| Entity Framework 6.5.1 | ORM ve veritabanı işlemleri |
| LINQ | Veri sorgulama |
| Visual Studio | Geliştirme ortamı |

## 🗂️ Uygulama Modülleri

### 1. Ana Menü

Müşteri, ürün ve sipariş yönetimi modülleri arasında geçiş yapılmasını sağlayan ana menü ekranıdır.

### 2. Müşteri Yönetimi

Müşteri bilgileri üzerinde aşağıdaki işlemler gerçekleştirilebilir:

- Yeni müşteri ekleme.
- Kayıtlı müşterileri listeleme.
- Müşteri bilgilerini güncelleme.
- Müşteri kayıtlarını silme.

Müşteri bilgileri; ad soyad, telefon numarası ve adres alanlarından oluşmaktadır.

### 3. Ürün Yönetimi

Çiçekçi işletmesinde bulunan ürünlerin yönetilmesini sağlar.

Kullanıcılar yeni çiçek ürünleri ekleyebilir, kayıtlı ürünleri görüntüleyebilir, ürün bilgilerini güncelleyebilir ve ürünleri silebilir.

Her ürün için ürün adı ve fiyat bilgisi tutulmaktadır.

### 4. Sipariş Yönetimi

Müşterilere ait siparişlerin oluşturulmasını ve takip edilmesini sağlar.

Sipariş bilgileri aşağıdaki alanlardan oluşmaktadır:

- Müşteri seçimi.
- Ürün seçimi.
- Sipariş adedi.
- Sipariş tarihi.
- Toplam sipariş tutarı.
- Teslimat durumu.

Siparişin toplam tutarı aşağıdaki formüle göre otomatik hesaplanmaktadır:

`Toplam Tutar = Ürün Fiyatı × Sipariş Adedi`

### 5. Satış İstatistikleri

Uygulama, müşteri bazlı temel satış istatistikleri sunmaktadır:

- En fazla sipariş veren müşterinin belirlenmesi.
- Toplam alışveriş tutarı en yüksek olan müşterinin belirlenmesi.

Bu istatistikler LINQ sorguları ve Entity Framework kullanılarak hesaplanmaktadır.

## 🗄️ Veritabanı Yapısı

Projede Entity Framework 6 ve Microsoft SQL Server kullanılmaktadır.

Veritabanı bağlantısı ve işlemleri `CicekciOtomasyondbcontext.cs` dosyasında tanımlanan DbContext sınıfı üzerinden yönetilmektedir.

Uygulamada üç temel model bulunmaktadır:

| Model | Açıklama |
|---|---|
| Customers | Müşteri bilgilerini saklar. |
| Products | Çiçek ürünlerinin isim ve fiyat bilgilerini saklar. |
| Orders | Sipariş bilgilerini saklar. |

### Veritabanı İlişkileri

- Bir müşteriye birden fazla sipariş ait olabilir.
- Bir ürün birden fazla siparişte kullanılabilir.
- Her sipariş bir müşteriye ve bir ürüne bağlıdır.

Entity Framework, bu ilişkileri navigation property ve veritabanı bağlamı üzerinden yönetmektedir.

## ⚙️ Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza klonlayın:

   ```bash
   git clone https://github.com/KULLANICI_ADI/CicekciOtomasyon.git
   ```

2. `CicekciOtomasyon.sln` dosyasını Visual Studio ile açın.

3. Bilgisayarınızda Microsoft SQL Server'ın kurulu ve çalışır durumda olduğundan emin olun.

4. `CicekciOtomasyon` veritabanını oluşturun veya geri yükleyin.

5. `App.config` dosyasındaki bağlantı dizesini kendi SQL Server sunucunuza göre düzenleyin:

   ```xml
   <connectionStrings>
       <add name="Cıcekcıdbcontext"
            connectionString="Data Source=SUNUCU_ADI;Initial Catalog=CicekciOtomasyon;Integrated Security=True"
            providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

6. Gerekli veritabanı tablolarının model sınıflarıyla uyumlu olduğundan emin olun.

7. Entity Framework 6 dahil olmak üzere gerekli NuGet paketlerini yükleyin.

8. Projeyi Visual Studio üzerinden derleyerek çalıştırın.

## 📦 Proje Dosya Yapısı

```text
CicekciOtomasyon/
│
├── Customers.cs
├── Products.cs
├── Orders.cs
│
├── CicekciOtomasyondbcontext.cs
│
├── Form1.cs
├── Müşteriler.cs
├── Ürünler.cs
├── Siparişler.cs
│
├── App.config
├── Program.cs
└── CicekciOtomasyon.sln
```

## 🎯 Projenin Amacı

Bu proje; masaüstü uygulama geliştirme, nesne-ilişkisel eşleme (ORM), veritabanı yönetimi, CRUD işlemleri, LINQ sorguları ve sipariş yönetimi süreçlerinde pratik deneyim kazanmak amacıyla geliştirilmiştir.

Ayrıca Entity Framework teknolojisinin Windows Forms uygulamalarıyla birlikte kullanılarak veritabanı tabanlı otomasyon sistemlerinin nasıl geliştirilebileceğini göstermektedir.

## 👩‍💻 Geliştirici

C#, Windows Forms, Entity Framework ve Microsoft SQL Server teknolojileri kullanılarak geliştirilmiştir.
