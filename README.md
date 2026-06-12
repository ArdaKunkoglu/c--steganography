# C# LSB Steganografi

Bu proje, LSB (Least Significant Bit) yöntemini kullanarak .png ve .bmp formatındaki resimlerin içerisine gizli metin mesajları gömmeyi ve bu mesajları geri çözmeyi sağlayan bir Windows Forms masaüstü uygulamasıdır.

---

## Ozellikler

* **Veri Gizleme:** Seçilen resmin piksellerindeki Kırmızı (R) renk kanalının son bitine metin bitlerini sırayla gömer.
* **Veri Cozme:** İçerisinde gizli mesaj barındıran şifreli resmi analiz ederek saklanmış metni deşifre eder.
* **Boyut Kontrolu:** Metnin, seçilen resmin piksel kapasitesini aşıp aşmadığını otomatik olarak hesaplar.
* **Kayipsiz Kayit:** Renk ve veri kaybını önlemek amacıyla şifrelenmiş resimleri .png olarak kaydeder.

---

## Teknolojiler

* **Dil:** C#
* **Arayuz:** Windows Forms (.NET Framework)
* **Yontem:** LSB (Least Significant Bit) Steganography

---

## Kurulum ve Calistirma

1. Projeyi bilgisayarınıza indirin.
2. Visual Studio ile .sln uzantılı proje dosyasını açın.
3. Projeyi derlemek ve çalıştırmak için F5 tuşuna basın.

---

## Kullanim

* **Mesaj Gizleme:** Resmi seçin, metni yazın ve Gizle ve Kaydet butonuna basın.
* **Mesaj Cozme:** Şifreli resmi seçin ve Mesajı Çöz butonuna basarak gizli metni görüntüleyin.
