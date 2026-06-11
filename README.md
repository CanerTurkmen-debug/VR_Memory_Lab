# Mekânsal Algı Ölçeği (VR Memory Lab) - Sanal Gerçeklik Tabanlı Bilişsel Test Simülasyonu

Mekânsal Algı Ölçeği, sanal gerçeklik (VR) teknolojileri kullanılarak kullanıcıların yön bulma, 3 boyutlu alanları zihninde haritalandırma ve görsel hafıza kapasitelerini ölçmek amacıyla geliştirilmiş interaktif bir simülasyon projesidir. Geleneksel test yöntemlerinin sınırlarını aşarak, kullanıcıyı doğrudan 3 boyutlu bir ortamın içine dahil eder ve gerçek zamanlı etkileşim verileri toplar.

##  Projenin Amacı ve Temel Dinamikleri

* **Gerçek Zamanlı Bilişsel Analiz:** Kullanıcıların sahne içerisindeki nesnelerle etkileşime girme, yönelim sağlama ve hafızada tutma reaksiyonları simülasyon içerisinde anlık olarak işlenir.
* **Tam Kapsamlı VR Etkileşimi:** Unity XR (Extended Reality) Interaction Toolkit kullanılarak; nesne tutma (grab), fırlatma, ışınlanma (teleportation) ve el takibi (hand tracking) gibi fiziksel VR mekanikleri donanımla tam uyumlu çalışacak şekilde sisteme entegre edilmiştir.
* **Aşamalı Seviye Tasarımı:** Artan zorluk derecelerine sahip farklı ortamlar ve test senaryoları kurgulanmıştır. Ortam, kullanıcıyı yönlendiren multimedya sunum dosyalarıyla (video ve ses yönlendirmeleri) desteklenmiştir.

##  Mimari ve Kullanılan Teknolojiler

* **Oyun ve Simülasyon Motoru:** Unity 3D
* **Ana Programlama Dili:** C#
* **Sanal Gerçeklik Altyapısı:** Unity XR Interaction Toolkit, OpenXR
* **Fizik Motoru:** Unity Physics (Mekansal etkileşimler ve çarpışma algılamaları için detaylı Collider ve Rigidbody konfigürasyonları)
