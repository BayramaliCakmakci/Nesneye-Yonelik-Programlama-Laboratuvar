# Nesneye Yönelik Programlama Laboratuvarı

# Hafta 3 - Akıllı Ev Bildirim Sistemi

## CihazYoneticisi neden oluşturuldu?

Hafta 2'de bütün cihaz işlemlerini Program sınıfında yapıyordum. Bu hafta kodun daha düzenli olması için cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemlerini CihazYoneticisi sınıfına taşıdım. Böylece Program sınıfında ağırlıklı olarak menü işlemleri kaldı.

## CihazYoneticisi neden doğrudan KonsolBildirimServisi sınıfına bağlı değildir?

İleride SMS veya e-posta gibi farklı bildirim yöntemleri eklemek istediğimde CihazYoneticisi sınıfını değiştirmek zorunda kalmamak için IBildirimServisi interface'ini kullandım.

## Bildirim servisi neden constructor üzerinden verilmektedir?

CihazYoneticisi sınıfının kendi bildirim servisini oluşturmasını istemediğim için bildirim servisini constructor üzerinden dışarıdan verdim. Böylece Dependency Injection kullanarak sınıflar arasındaki bağımlılığı azalttım.

## Kullanılan SOLID prensipleri ve kullanım amaçları

- **SRP (Single Responsibility Principle):** Her sınıfın kendi görevinden sorumlu olması için menü, cihaz yönetimi ve bildirim işlemlerini birbirinden ayırdım.
- **OCP (Open/Closed Principle):** Mevcut kodu değiştirmeden farklı bildirim servisleri ekleyebilmek için IBildirimServisi interface'ini kullandım.
- **LSP (Liskov Substitution Principle):** Lamba, Klima ve GuvenlikSistemi nesnelerini Cihaz türü üzerinden kullanarak ortak bir listede tutabildim.
- **ISP (Interface Segregation Principle):** Güvenlik sisteminin ayarlanabilir bir özelliği olmadığı için IAyarlanabilir interfaceini sadece Lamba ve Klima sınıflarında kullandım.
- **DIP (Dependency Inversion Principle):** CihazYoneticisi sınıfını doğrudan KonsolBildirimServisi sınıfına değil, IBildirimServisi interfaceine bağımlı hale getirdim.