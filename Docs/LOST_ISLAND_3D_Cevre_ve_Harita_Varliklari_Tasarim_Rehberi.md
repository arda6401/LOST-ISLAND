# LOST ISLAND

## Güncel durum — 23 Aralık 2026

Rehber çevre sanatının hedef standardını tanımlar. `Art/Environment/Village/House_A` altında Blender kaynağı, FBX, dokular ve önizleme bulunuyor. Unity prototip sahnesinde bekleme adası ve çevre varlıkları kullanılıyor.

Siluet testi için yalnızca ilgili yüzeyler `SilhouetteOccluder` katmanına alınmalı. Bu katman Mobile Renderer’ın Opaque ve Prepass maskelerinde açık kalmalı. Görsel sonucu oyun kamerasında ayrıca kontrol edin.

## 3D Çevre ve Harita Varlıkları Tasarım Rehberi

**Belge türü:** Sanat yönetimi ve çevre modelleme standardı\
**Sürüm:** 1.0\
**Durum:** İlk görsel standart --- geliştirilebilir\
**Kapsam:** Ada çevresi, binalar, yapılar, doğal varlıklar ve harita
objeleri

------------------------------------------------------------------------

## 1. Belgenin amacı

Bu belge, LOST ISLAND projesinde üretilecek çevre modellerinin aynı
görsel dünyaya ait görünmesini sağlamak için hazırlanmıştır.

Hedef; gerçek dünyadaki yapıların birebir kopyalarını üretmek değil,
oyunun stiline uygun, kolay tanınan, temiz silüetli ve kendine özgü
kimliği olan **stilize 3D çevre varlıkları** oluşturmaktır.

Bu standart; konsept tasarımından 3D bloklamaya, materyal hazırlığından
Unity içindeki son görünüme kadar bütün çevre varlıklarında referans
alınmalıdır.

Kapsama giren örnek varlıklar:

-   AURA Merkezi ve araştırma tesisleri
-   Gizli üs ve gözetleme yapıları
-   Yerleşim evleri ve küçük dükkânlar
-   Maden alanı yapıları
-   Eski harabeler
-   Sahil köyü ve liman yapıları
-   Bataklık yapıları ve ahşap platformlar
-   Tarla, sera ve çiftlik objeleri
-   Enerji santrali
-   Ağaçlar, çalılar, kayalar ve diğer doğal varlıklar
-   Çitler, lambalar, tabelalar, sandıklar, variller ve dekoratif
    objeler

------------------------------------------------------------------------

## 2. LOST ISLAND sanat yönetimi

### 2.1 Ana stil

-   **Stil:** Stylized Low-Poly / Chunky 3D
-   **Genel görünüm:** Renkli, sade, güçlü, okunaklı ve oyunlaştırılmış.
-   **Form dili:** Geniş yüzeyler, belirgin hacimler ve kontrollü
    köşeler.
-   **Detay seviyesi:** Orta-düşük; oyun kamerasında kaybolan mikro
    detaylardan kaçınılır.
-   **Yüzey karakteri:** Ağırlıklı olarak mat veya hafif saten.
-   **Gerçekçilik seviyesi:** Fotoğraf gerçekçiliği hedeflenmez.
-   **Dünya hissi:** Keşfedilebilir, canlı, hafif macera tonuna sahip
    bir araştırma adası.

Modeller, tek başlarına güzel görünmenin yanında bir araya geldiklerinde
de aynı oyunun parçası gibi görünmelidir.

### 2.2 Görsel öncelik sırası

Bir çevre varlığı değerlendirilirken aşağıdaki sıra korunmalıdır:

1.  İlk bakışta tanınabilir silüet
2.  Oyun kamerası mesafesinde okunabilir ana hacimler
3.  Varlığın bulunduğu bölgeye uygun görsel kimlik
4.  Temiz ve tutarlı geometri
5.  Dengeli renk dağılımı
6.  Yakından bakıldığında fark edilen ikincil detaylar

Bir detay varlığın genel okunurluğunu azaltıyorsa kullanılmamalıdır.

### 2.3 Dünya genelinde tutarlılık

LOST ISLAND farklı biyomlara ve bölgelere sahip olsa da bütün bölgeler
ortak bir sanat yönetimini paylaşmalıdır.

-   Bölgeler renk, malzeme ve yapı karakteri bakımından farklılaşabilir.
-   Geometri dili, detay yoğunluğu ve materyal yaklaşımı ortak
    kalmalıdır.
-   Bir bölge diğerlerinden daha gerçekçi veya çok daha detaylı
    görünmemelidir.
-   Renk çeşitliliği korunmalı; ancak her varlık aynı anda çok fazla
    vurgu rengi kullanmamalıdır.

------------------------------------------------------------------------

## 3. Geometri ve form kuralları

### 3.1 Genel geometri

-   Modeller basitleştirilmiş, hacimli ve stilize formlardan
    oluşturulmalıdır.
-   Ana kütleler kolay okunabilen büyük geometrik parçalar halinde
    tasarlanmalıdır.
-   İnce ve karmaşık gerçekçi ayrıntılar yerine kontrollü, belirgin
    yüzey geçişleri tercih edilmelidir.
-   Gereksiz çıkıntılar, küçük vidalar, yoğun oluklar ve karmaşık yüzey
    desenleri kullanılmamalıdır.
-   Modelin ana formunu desteklemeyen parçalar eklenmemelidir.
-   Modelin farklı açılardan görünümü tutarlı olmalıdır; yalnızca tek
    bir açıdan iyi görünmesi yeterli değildir.
-   Kenar yumuşatma veya bevel kullanımı formu belirginleştirecek kadar
    olmalı, bütün kenarları aşırı yuvarlamamalıdır.

### 3.2 Silüet ve okunabilirlik

-   Her önemli yapının uzaktan ayırt edilebilen kendine özgü bir dış
    hattı olmalıdır.
-   Ana kütleler birbirine karışmamalıdır.
-   İnce parçalar oyun kamerasında kaybolmayacak ölçüde
    sadeleştirilmelidir.
-   Aynı türdeki varlıklar bile çatı biçimi, yükseklik, genişlik veya
    ana hacim dağılımıyla birbirinden ayrılmalıdır.
-   Küçük dekoratif objeler, çevredeki zemin ve bitki örtüsüyle birleşip
    görünmez hale gelmemelidir.
-   Önemli oyun alanlarının sınırları çevre geometrisiyle anlaşılır
    olmalıdır.

### 3.3 Abartı ve oran

-   Gerçek dünyadaki ölçüler birebir uygulanmak zorunda değildir.
-   Oyun kamerasında okunurluğu artırmak için kapı, pencere, çatı
    kenarı, kolon ve benzeri parçalar kontrollü biçimde büyütülebilir.
-   Abartı, modelin oyuncak gibi rastgele görünmesine değil, tutarlı bir
    oyun estetiğine hizmet etmelidir.
-   Aynı varlık ailesindeki oran dili korunmalıdır.
-   Oyuncunun geçeceği, saklanacağı veya etkileşime gireceği alanlar
    görsel tasarımla çelişmemelidir.

### 3.4 Modüler yapı yaklaşımı

Tekrar kullanılabilecek çevre parçaları mümkün olduğunca modüler
hazırlanmalıdır.

Örnek modüler parçalar:

-   Duvar ve köşe duvar parçaları
-   Kapı ve pencere modülleri
-   Çatı parçaları
-   Merdiven ve korkuluklar
-   Beton temel ve kolonlar
-   Ahşap kirişler ve platformlar
-   Çit ve bariyer parçaları
-   Yol kenarı ve kaldırım parçaları

Modüler parçalar birleştirildiğinde boşluk, çakışma veya belirgin ölçek
farkı oluşturmamalıdır. Tekrar kullanım, her yapının birbirinin kopyası
gibi görünmesine neden olmamalıdır.

------------------------------------------------------------------------

## 4. Bölgesel tasarım kimliği

Her bölgenin kendine özgü görsel karakteri bulunmalıdır. Bu farklılıklar
ortak LOST ISLAND stilinden kopmadan oluşturulmalıdır.

### 4.1 AURA Merkezi

**Kimlik:** Adanın ana araştırma ve teknoloji tesisi.

-   Beyaz, açık gri ve orta-koyu gri ana yüzeyler
-   Cam mavisi veya enerji mavisi vurgular
-   Az miktarda turuncu uyarı ve yönlendirme detayı
-   Büyük, temiz ve geometrik bina kütleleri
-   Merkezi kubbe veya belirgin araştırma ekipmanı
-   Kontrollü teknolojik detaylar; aşırı karmaşık bilim kurgu
    görünümünden kaçınma
-   Geniş girişler, avlu ve okunabilir bağlantı yolları

AURA Merkezi, adanın diğer yapılarından daha gelişmiş görünmelidir;
ancak oyunun stilize çevre diliyle aynı dünyada kalmalıdır.

### 4.2 Gizli Üs

**Kimlik:** Kontrollü erişime sahip, araştırma veya güvenlik amaçlı
tesis.

-   Koyu gri, taş grisi ve soğuk mavi tonları
-   Sınırlı turuncu uyarı detayları
-   Güçlü ve kapalı dış silüet
-   Gözetleme noktaları, antenler ve güvenlik çevre elemanları
-   Çevre araziye uyum sağlayan giriş ve bağlantılar

### 4.3 Maden Alanı

**Kimlik:** Endüstriyel çalışma alanı.

-   Kum beji, toprak kahvesi ve taş tonları
-   Koyu metal yardımcı parçalar
-   Ahşap veya metal destek yapıları
-   Büyük ve kolay okunan maden ekipmanları
-   Kaya kümeleri, kazı alanları ve malzeme istifleri
-   Az sayıda belirgin uyarı rengi

### 4.4 Yerleşim

**Kimlik:** Adanın gündelik yaşam alanı.

-   Sıcak çatı renkleri: kiremit, turuncu-kırmızı ve kahverengi
-   Açık duvar renkleri ve kontrollü pastel tonlar
-   Basit, farklı silüetlere sahip evler
-   Bahçe, çit, sokak lambası ve küçük çevre objeleri
-   Tekrarlanan evlerde çatı, cephe veya renk varyasyonları

### 4.5 Eski Harabeler

**Kimlik:** Adanın geçmişinden kalmış, keşif hissi taşıyan alan.

-   Taş grisi, soluk kum ve yosun yeşili
-   Kırılmış veya eksilmiş büyük yapı parçaları
-   Basit ama karakterli taş sütunlar, duvarlar ve kemerler
-   Kontrollü bitki istilası
-   Rastgele küçük taş yığınları yerine anlamlı büyük kırık formlar

Harabeler yıpranmış görünmeli; ancak yoğun gerçekçi hasar dokularıyla
doldurulmamalıdır.

### 4.6 Bataklık

**Kimlik:** Sulak, geçişi zor ve doğal alan.

-   Koyu ve orta yeşiller, çamur kahvesi ve su mavisi
-   Ahşap yürüyüş platformları ve küçük köprüler
-   Basitleştirilmiş sazlıklar, kökler ve çalılar
-   Su kenarlarında okunabilir kıyı geçişleri
-   Renk çeşitliliği korunurken aşırı karanlık ve tekdüze görünümden
    kaçınma

### 4.7 Sahil Köyü

**Kimlik:** Sıcak, açık ve kıyı yaşamını yansıtan yerleşim.

-   Açık kum, soluk taş ve sıcak ahşap tonları
-   Turkuaz ve açık mavi çevre vurguları
-   Küçük evler, iskeleler, tekneler ve kıyı objeleri
-   Palmiye ve kıyı bitkileri
-   Güneşli ve canlı görünümü destekleyen sade formlar

### 4.8 Tarla Bölgesi

**Kimlik:** Tarımsal üretim alanı.

-   Toprak kahvesi, saman sarısı ve farklı yeşil tonları
-   Büyük ve okunabilir tarla şeritleri
-   Basit ahırlar, depolar, çitler ve sulama objeleri
-   Bitki sıralarında düzenli ama aşırı mekanik olmayan tekrar
-   Uzaktan kolay ayırt edilebilen ürün ve arazi renk blokları

### 4.9 Enerji Santrali

**Kimlik:** Adanın enerji altyapısı.

-   Açık ve koyu gri ana gövde
-   Kontrollü mavi enerji veya cam yüzeyleri
-   Az miktarda turuncu güvenlik vurgusu
-   Büyük jeneratör, boru, tank ve soğutma yapıları
-   Basitleştirilmiş ama güçlü endüstriyel silüet
-   AURA Merkezi ile teknolojik akrabalık; ancak farklı yapı karakteri

------------------------------------------------------------------------

## 5. Renk sistemi ve materyal standardı

### 5.1 Temel renk yaklaşımı

Çevre varlıklarında dengeli bir renk hiyerarşisi kullanılmalıdır:

-   **Ana renk:** Varlığın kimliğini belirleyen geniş yüzeyler.
-   **İkincil renk:** Ana rengi destekleyen yapı veya parça yüzeyleri.
-   **Koyu nötr:** Derinlik, birleşim ve görsel denge sağlayan alanlar.
-   **Vurgu rengi:** Az miktarda kullanılan, varlığı veya bölgeyi ayırt
    eden renk.
-   **Doğal renk:** Çevreyle bütünleşen taş, toprak, bitki ve ahşap
    tonları.

Renkler birbirleriyle yarışmamalı; vurgu rengi modelin tamamını
kaplamamalıdır.

### 5.2 Başlangıç paleti

Bu palet başlangıç referansıdır; her varlığın bütün renkleri kullanması
gerekmez.

  -----------------------------------------------------------------------
  Renk rolü               Örnek renk              Kullanım
  ----------------------- ----------------------- -----------------------
  Açık nötr               Kırık beyaz / açık gri  AURA yapıları, beton,
                                                  açık yüzeyler

  Koyu nötr               Antrasit / koyu gri     Çerçeveler, metal
                                                  parçalar, gölgeli
                                                  alanlar

  Sıcak vurgu             Turuncu                 Uyarı şeritleri,
                                                  işaretler, seçili
                                                  detaylar

  Cam mavisi              Orta mavi / cam mavisi  Pencereler, enerji
                                                  yüzeyleri

  Doğal yeşil             Çimen ve yaprak yeşili  Bitkiler ve çevre

  Toprak tonu             Kum beji / kahverengi   Zemin, ahşap ve kaya

  Çatı tonu               Kiremit /               Yerleşim yapıları
                          turuncu-kırmızı         
  -----------------------------------------------------------------------

### 5.3 Bölgesel renk dağılımı

-   AURA Merkezi ve Enerji Santrali daha soğuk ve teknolojik renkler
    kullanabilir.
-   Yerleşim ve Sahil Köyü daha sıcak ve davetkâr tonlara sahip
    olabilir.
-   Maden Alanı ve Tarla Bölgesi toprak tonlarını öne çıkarabilir.
-   Bataklık ve Eski Harabeler yeşil, taş ve çamur tonlarıyla
    ayrışabilir.
-   Her bölgede çevre renkleri birbirini tamamen bastırmamalıdır.

### 5.4 Silahlarla görsel uyum

Çevre modelleri, LOST ISLAND silah tasarım rehberindeki temel yüzey ve
geometri yaklaşımıyla uyumlu olmalıdır:

-   Mat veya hafif saten yüzeyler
-   Kontrollü renk kullanımı
-   Geniş ve temiz yüzeyler
-   Hacimli, stilize formlar
-   Gereksiz mikro detaylardan kaçınma

Silah ve çevre modellerinin aynı sanat yönetiminden çıkmış görünmesi
hedeflenmelidir.

------------------------------------------------------------------------

## 6. Materyal ve yüzey karakteri

### 6.1 Materyal karakteri

-   Ana yüzeyler mat veya hafif saten olmalıdır.
-   Ahşap, taş, beton ve metal birbirinden öncelikle renk ve basit yüzey
    karakteriyle ayrılmalıdır.
-   Cam yüzeyler okunabilir olmalı; aşırı ayna gibi yansımamalıdır.
-   Metal hissi gerektiğinde sınırlı parlaklık kullanılmalıdır.
-   Aşırı parlak, krom benzeri yüzeyler temel görünüm olarak tercih
    edilmemelidir.
-   Farklı materyallerin ayrımı, yüksek çözünürlüklü dokulardan çok
    renk, değer ve form ile anlatılmalıdır.

### 6.2 Doku kullanımı

-   Doku detayları düşük veya orta yoğunlukta tutulmalıdır.
-   Büyük renk blokları ve temiz yüzeyler önceliklidir.
-   Gürültülü yüzeyler, yoğun kir, pas ve gerçekçi aşınma efektleri
    varsayılan stil olmamalıdır.
-   Küçük doku detayları yalnızca yakın planda gerçekten fark
    yaratıyorsa eklenmelidir.
-   Tekrarlanan dokuların belirgin biçimde göze çarpması önlenmelidir.

### 6.3 Yaşlandırma ve hasar

Eski veya terk edilmiş alanlarda yaşlandırma kullanılabilir; ancak bu
işlem kontrollü yapılmalıdır.

-   Hasar, yapının ana formunu bozacak kadar yoğun olmamalıdır.
-   Büyük kırık parçalar ve eksik yüzeyler, rastgele çiziklerden daha
    önceliklidir.
-   Yosun, bitki ve kir; bölgenin kimliğini destekleyecek kadar
    kullanılmalıdır.
-   Yeni ve bakımlı alanlarda gereksiz yıpranma bulunmamalıdır.

------------------------------------------------------------------------

## 7. Doğal çevre varlıkları

Ağaç, çalı, kaya ve benzeri doğal varlıklar da aynı geometri ve renk
standardına uymalıdır.

### 7.1 Ağaçlar

-   Yaprak kütleleri tek tek küçük yapraklar yerine okunabilir büyük
    kümeler halinde tasarlanmalıdır.
-   Gövde ve dallar stilize, hacimli ve sade olmalıdır.
-   Aynı ağaç türünde yükseklik, taç genişliği ve renk varyasyonları
    kullanılabilir.
-   Orman alanlarında aynı modelin arka arkaya kopyalanmış görünmesinden
    kaçınılmalıdır.

### 7.2 Çalılar ve küçük bitkiler

-   Büyük ve net renk kütleleri tercih edilmelidir.
-   İnce yapraklar ve küçük dallar oyun kamerasında kayboluyorsa
    sadeleştirilmelidir.
-   Bitkiler zemine doğal biçimde oturmalı, havada duruyormuş gibi
    görünmemelidir.
-   Bölgeye göre bitki yoğunluğu ve renkleri değişebilir.

### 7.3 Kayalar

-   Kayalar basitleştirilmiş, belirgin yüzeyli ve hacimli olmalıdır.
-   Aynı kaya modelinde ölçek ve dönüş varyasyonları kullanılabilir.
-   Çok küçük taşlar yalnızca kompozisyonu destekliyorsa eklenmelidir.
-   Kaya kümeleri tek bir büyük kütle gibi birleşmemeli; ana parçalar
    okunabilir kalmalıdır.

### 7.4 Su ve kıyı objeleri

-   Su yüzeyi çevrenin renk ve ışık diliyle uyumlu olmalıdır.
-   Kıyı geçişlerinde kum, taş ve su arasında temiz bir sınır
    kurulmalıdır.
-   İskele, köprü ve platformlar büyük, okunabilir ahşap veya taş
    parçalarından oluşturulmalıdır.
-   Suya yakın objelerin zemine oturuşu ve yükseklikleri kontrol
    edilmelidir.

------------------------------------------------------------------------

## 8. Teknik modelleme ve organizasyon standardı

### 8.1 Model organizasyonu

-   Modelin ana parçaları düzenli ve anlaşılır biçimde
    isimlendirilmelidir.
-   Gereksiz iç yüzeyler ve görünmeyen geometri temizlenmelidir.
-   Pivot noktası, Unity'de kullanılacağı konuma göre tutarlı
    belirlenmelidir.
-   Ölçek ve yön bilgisi dışa aktarımdan önce kontrol edilmelidir.
-   Tekrar kullanılabilecek parçalar ayrı nesneler veya modüler
    varlıklar olarak hazırlanmalıdır.
-   Orijinal çalışma dosyası saklanmalıdır.

Örnek isimlendirme:

``` text
ENV_AURA_MainBuilding
ENV_AURA_Dome
ENV_AURA_Helipad
ENV_AURA_Fence
ENV_AURA_Lamp
ENV_AURA_Bench

ENV_Village_House_A
ENV_Village_House_B
ENV_Village_Roof_Tile
ENV_Village_Fence

ENV_Nature_Tree_Pine_A
ENV_Nature_Bush_A
ENV_Nature_Rock_Medium_A
```

### 8.2 Ölçek ve pivot

-   Varlıklar Unity sahnesinde tutarlı ölçekle kullanılmalıdır.
-   Kapı, pencere, merdiven ve korkuluk gibi parçalar oyuncu
    karakterinin boyutuyla karşılaştırılarak kontrol edilmelidir.
-   Zemine yerleşen objelerin pivotu mümkün olduğunda taban merkezinde
    bulunmalıdır.
-   Döndürülecek veya birleştirilecek modüler parçaların pivotları
    kullanım amacına göre ayarlanmalıdır.
-   Dışa aktarım öncesinde dönüş ve ölçek değerleri kontrol edilmelidir.

### 8.3 Modüler varlıkların hazırlanması

-   Birbirine bağlanan modüller ortak ölçü ve bağlantı noktalarına sahip
    olmalıdır.
-   Duvar, çit, yol kenarı ve platform parçaları kolayca
    birleştirilebilmelidir.
-   Modüller arasında görünür boşluk veya geometri çakışması
    oluşmamalıdır.
-   Tekrar kullanılan parçalar renk, ölçek veya yerleşim
    varyasyonlarıyla çeşitlendirilebilir.
-   Modülerlik, çevrenin tekdüze görünmesine neden olmamalıdır.

### 8.4 Teknik bütçe

Bu belge henüz kesin poligon, materyal veya texture bütçesi tanımlamaz.

Poligon sayısı, texture çözünürlüğü, materyal sayısı ve LOD ihtiyacı her
varlığın boyutuna, ekrandaki kapladığı alana, kullanım sıklığına ve
hedef platforma göre belirlenmelidir.

Performans hedefleri ve gerçek oyun içi testler yapıldıkça sayısal
sınırlar ayrıca tanımlanacaktır.

------------------------------------------------------------------------

## 9. Unity kontrol standardı

Model yalnızca modelleme yazılımında değil, Unity içindeki gerçek oyun
kamerasında da kontrol edilmelidir.

Kontrol edilecekler:

-   Modelin sahnede doğru ölçekte görünmesi
-   Oyuncu kamerası mesafesinde ana silüetin kaybolmaması
-   Materyal renklerinin oyun ışığında bozulmaması
-   Gereksiz parlama veya çok koyu alan oluşmaması
-   Modelin farklı çevre ışıklarında okunabilir kalması
-   Zemine doğru oturması ve diğer objelerle çakışmaması
-   Gerekli durumlarda Collider ve etkileşim alanlarının görsel modelden
    bağımsız düzenlenmesi
-   Tekrarlanan objelerin sahnede belirgin desen oluşturup
    oluşturmadığının kontrol edilmesi
-   Hedef platform için performansın test edilmesi

### 9.1 Oyun kamerası önceliği

LOST ISLAND modelleri, yalnızca yakın plan render görüntüsüne göre
değerlendirilmemelidir.

Ana değerlendirme, modelin gerçek oyun kamerasında ve gerçek oyun
mesafesinde nasıl göründüğüdür.

Bir detay yakın planda güzel görünse bile oyun kamerasında fark
edilmiyorsa öncelikli değildir. Buna karşılık ana silüeti güçlendiren
büyük form değişiklikleri önemlidir.

------------------------------------------------------------------------

## 10. Üretim iş akışı

Her yeni çevre varlığı aşağıdaki sırayla hazırlanmalıdır:

1.  **Rol ve bölge:** Varlığın hangi bölgede kullanılacağı ve oyun
    içindeki görevi belirlenir.
2.  **Görsel kimlik:** Ana renkler, malzemeler ve karakter belirlenir.
3.  **Silüet taslağı:** Önce genel dış hat ve büyük hacimler çözülür.
4.  **3D bloklama:** Ana kütleler oluşturulur; küçük detaylara geçilmez.
5.  **Oran kontrolü:** Model farklı açılardan ve oyun kamerasında
    incelenir.
6.  **İkincil parçalar:** Ana formu destekleyen kapı, pencere, kolon,
    çatı ve benzeri parçalar eklenir.
7.  **Materyal:** Mat veya hafif saten yüzey yaklaşımı uygulanır.
8.  **Çevresel detay:** Yalnızca modele ve bölgeye katkı sağlayan
    objeler eklenir.
9.  **Unity testi:** Model gerçek sahne, ışık ve kamera altında kontrol
    edilir.
10. **Revizyon:** Okunurluğu azaltan veya sanat yönetiminden sapan
    unsurlar düzeltilir.
11. **Teslim:** Model, materyaller ve kaynak dosyaları düzenli şekilde
    saklanır.

------------------------------------------------------------------------

## 11. Kalite kontrol listesi

Her çevre varlığı tamamlanmadan önce aşağıdaki maddeler kontrol
edilmelidir.

### Görsel kalite

-   [ ] Varlığın silüeti uzaktan kolayca ayırt ediliyor.
-   [ ] Ana hacimler sade ve okunaklı.
-   [ ] Bölgenin görsel kimliği doğru yansıtılıyor.
-   [ ] Ana ve ikincil renkler dengeli.
-   [ ] Vurgu rengi kontrollü kullanılmış.
-   [ ] Geometri stilize, hacimli ve tutarlı.
-   [ ] Gereksiz küçük detay bulunmuyor.
-   [ ] Materyaller aşırı parlak değil.
-   [ ] Model diğer LOST ISLAND varlıklarıyla aynı dünyaya ait
    görünüyor.

### Teknik kalite

-   [ ] Model doğru ölçek ve yönde hazırlanmış.
-   [ ] Pivot noktası kullanım amacına uygun.
-   [ ] Gereksiz iç yüzeyler ve geometri temizlenmiş.
-   [ ] Modüler parçalar düzgün birleşiyor.
-   [ ] Materyal ve texture bağlantıları kontrol edilmiş.
-   [ ] Unity'ye doğru şekilde aktarılmış.
-   [ ] Gerekli Collider ve etkileşim alanları kontrol edilmiş.
-   [ ] Oyun kamerasında okunaklı.
-   [ ] Hedef platform için performans kontrolü yapılmış.
-   [ ] Kaynak modelleme dosyası saklanmış.

------------------------------------------------------------------------

## 12. Tasarımda kaçınılacaklar

-   Fotoğraf gerçekçiliğine yönelmek
-   Aşırı küçük mekanik veya mimari detaylarla modeli doldurmak
-   Her bölgeye aynı renk dağılımını vermek
-   Çok fazla vurgu rengi kullanmak
-   Rastgele çizik, pas ve kir eklemek
-   Silüeti bozan gereksiz çıkıntılar oluşturmak
-   Yalnızca yakın plan görünümüne göre modellemek
-   Farklı çevre varlıklarının geometri ve materyal kalitesini
    birbirinden koparmak
-   Tekrarlanan modelleri hiçbir varyasyon olmadan yoğun biçimde
    kullanmak
-   Çevre objelerini oyuncu hareketini veya oyun alanının
    okunabilirliğini bozacak şekilde yerleştirmek
-   Sadece güzel görünen fakat oyun kamerasında seçilemeyen detaylara
    gereğinden fazla zaman ayırmak

------------------------------------------------------------------------

## 13. İlk örnek varlık: AURA Merkezi

AURA Merkezi, çevre sanat yönetiminin ilk büyük referans yapısı olarak
kullanılabilir.

### 13.1 Görsel kimlik

-   Açık gri ve kırık beyaz ana yapı
-   Orta ve koyu gri yardımcı yüzeyler
-   Cam mavisi veya enerji mavisi vurgular
-   Az miktarda turuncu uyarı detayı
-   Büyük ve geometrik bina kütleleri
-   Merkezde belirgin araştırma kubbesi
-   Okunaklı giriş, avlu ve bağlantı yolları

### 13.2 Modelleme yaklaşımı

AURA Merkezi tek parça, karmaşık bir model olarak hazırlanmak zorunda
değildir. Ana yapı ve belirgin yardımcı parçalar ayrı modellenebilir.

Önerilen ana parçalar:

``` text
ENV_AURA_Center
├── MainBuilding
├── CentralTower
├── ResearchDome
├── SideWings
├── MainEntrance
├── Windows
├── Helipad
├── Antenna
├── Courtyard
├── Fence
└── Props
```

Bu ayrım, modelin düzenli geliştirilmesini ve gerektiğinde parçalarının
değiştirilmesini kolaylaştırır.

### 13.3 Referansın kullanım amacı

AURA Merkezi'nin ilk konsept görseli, kesin model ölçüsü veya teknik
üretim dosyası olarak değil, aşağıdaki konularda görsel referans olarak
kullanılmalıdır:

-   Genel silüet
-   Hacim dağılımı
-   Renk hiyerarşisi
-   Materyal karakteri
-   Detay yoğunluğu
-   Bölge içindeki görsel ağırlık

Nihai model Unity oyun kamerasında test edilerek gerektiğinde
sadeleştirilmeli veya yeniden düzenlenmelidir.

------------------------------------------------------------------------

## 14. Nihai tasarım ilkesi

**LOST ISLAND çevre varlıkları; sade, hacimli, stilize, bölgesel kimliği
güçlü ve oyun kamerasında kolayca okunabilir olmalıdır.**

Bir yapının başarılı olması, üzerinde çok fazla detay bulunmasına bağlı
değildir. Başarılı model; ilk bakışta tanınan, bulunduğu bölgeye ait
hissedilen, diğer varlıklarla görsel uyum taşıyan ve gerçek oyun
kamerasında temiz görünen modeldir.

Bu belge, LOST ISLAND'ın mevcut harita ve AURA Merkezi konseptinden
hareketle hazırlanmış başlangıç standardıdır. Yeni çevre modelleri, oyun
içi testler ve sanat yönetimi kararları geldikçe sürümlenerek
geliştirilecektir.

------------------------------------------------------------------------

**LOST ISLAND --- 3D Art Direction**\
*Çevre ve harita varlıkları tasarım standardı / v1.0*
