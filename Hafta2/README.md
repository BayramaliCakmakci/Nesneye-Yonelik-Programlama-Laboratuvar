# Nesneye Yönelik Programlama Laboratuvarı

## Hafta 2 - Akıllı Ev Sistemi

### Cihaz sınıfındaki değişiklikler
Hafta 1'de kullanılan Cihaz sınıfı abstract sınıfa dönüştürüldü. Kimlik, Ad ve AcikMi özellikleri korundu. Enum yapısı kaldırıldı.

### Cihazların ayrı sınıflara ayrılması
Lamba, Klima ve GuvenlikSistemi sınıfları Cihaz sınıfından türetildi. Böylece her cihazın kendine özel özellikleri ve davranışları ayrı sınıflarda tanımlandı.

### IAyarlanabilir interface kullanımı
Lamba ve Klima ayarlanabilir özelliklere sahip olduğu için IAyarlanabilir interface'ini uygulamaktadır. Güvenlik sistemi yalnızca açılıp kapatıldığı için bu interface'i kullanmamaktadır.

### Kullanılan OOP kavramları
- Abstraction
- Inheritance
- Encapsulation
- Polymorphism
- Interface
- Exception Handling