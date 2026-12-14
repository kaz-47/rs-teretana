# Slične aplikacije

Prije modela baze pogledali smo dvije aplikacije za upravljanje teretanom: Gymdesk i GymMaster. Obje se plaćaju mjesečno i rade u pregledniku. Probni nalog nismo otvarali, pa su snimke ekrana iz njihove javne dokumentacije (izvori su na dnu). Gledali smo samo ono što radi recepcija: prodaju članarine, dolaske, uplate i prodaju robe.

## Gymdesk

Gymdesk koriste uglavnom borilački klubovi, studiji i manje teretane. Sve o članu je na jednom ekranu, profilu člana: podaci, članarine, dolasci i uplate.

### Dodavanje članarine

![Gymdesk, potvrda članarine](slicne-aplikacije/gymdesk-1-dodavanje-clanarine.png)

Članarina se dodaje s profila člana. Recepcioner izabere paket, a forma ponudi datum početka, datum prve uplate i cijenu, koju može promijeniti samo za tog člana. Ako član već ima članarinu s ponavljajućim plaćanjem, Gymdesk pita da li tu staru prekinuti.

Od ovoga smo uzeli redoslijed: prvo član, pa paket, pa naplata. Cijenu recepcioner kod nas ne mijenja, ali se kopira u članarinu (`Memberships.Price`), da kasnija promjena cijene paketa ne promijeni staru prodaju. Upozorenje o postojećoj članarini kod nas je pravilo: nova članarina počinje dan nakon kraja važeće.

### Dolasci

![Gymdesk, dolasci člana](slicne-aplikacije/gymdesk-2-dolasci.png)

Na profilu je grafikon dolazaka po danima. Član se prijavljuje kodom, karticom, QR kodom ili preko aplikacije za članove.

Mi uzimamo karticu s QR kodom (#13). Čitač upiše broj kartice u polje kao tastatura, pa recepcioner ne kuca. Grafikon dolazaka imamo samo na dashboardu, za cijelu teretanu (#20).

### Uplate

![Gymdesk, uplate na profilu člana](slicne-aplikacije/gymdesk-3-uplate.png)

Uplate stoje na profilu, s načinom plaćanja i datumom. Ručnu uplatu (gotovina) uposlenik sam označi kao plaćenu. Na ovom prikazu nema valute ni kursa.

Kod nas se sve plaća na recepciji, pa automatsko terećenje kartice ne pravimo. Uz svaku uplatu čuvamo valutu, iznos, kurs i iznos u KM, jer se naplaćuje u KM ili EUR.

## GymMaster

GymMaster ima više dijelova za veće teretane: kontrolu ulaza na vrata, kasu i zalihe. Zato smo iz njega uzeli prodaju robe i prijem od dobavljača.

### Dodavanje članarine

![GymMaster, dodavanje članarine](slicne-aplikacije/gymmaster-1-dodavanje-clanarine.png)

Forma je slična kao u Gymdesku: kategorija, vrsta članarine, datum početka, datum prve uplate, šifra popusta i cijena. Poslije spremanja članarina se plaća na kasi, kao poseban korak. Taj odvojeni korak naplate je kod nas korak 3 u prodaji članarine (#9 i #10). Kategorije članarina i šifre popusta nismo uzeli.

### Odbijen ulaz

![GymMaster, odbijen ulaz](slicne-aplikacije/gymmaster-2-odbijen-ulaz.png)

Kad član pokuša ući bez važeće članarine ili s dugom, recepciji iskoči crveni prozor s razlogom, npr. dug (Overdue Account), nema članarine (No Membership) ili su potrošeni dolasci (Expired). GymMaster bilježi i svaki odbijen pokušaj.

Mi dolazak isto odbijamo s razlogom: članarina je istekla ili nikad nije uplaćena (#12). Odbijene pokušaje ne upisujemo u bazu, samo prikažemo poruku.

### Prodaja na kasi

![GymMaster, naplata na kasi](slicne-aplikacije/gymmaster-3-prodaja.png)

Prodaja ima korpu sa stavkama, uposlenika i člana. Član nije obavezan, ali GymMaster preporučuje da se doda, jer je onda lakši povrat. Plaća se gotovinom, karticom, poklon bonom ili se iznos upiše članu kao dug.

To smo uzeli skoro isto: prodaja suplemenata ima stavke, a član nije obavezan (`SupplementSales.MemberId` može biti prazan). Uposlenik koji je naplatio piše u uplati. Poklon bonove i plaćanje na dug nismo uzeli.

### Prijem robe

![GymMaster, prijem robe](slicne-aplikacije/gymmaster-4-prijem-robe.png)

Za svaki proizvod se upiše primljena količina i nabavna cijena, a na dnu je ukupan iznos. Proizvodi se mogu filtrirati po dobavljaču. Kod nas je to prijem robe (#16): zaglavlje s dobavljačem i brojem otpremnice, a stavke s količinom i nabavnom cijenom. Zaliha se mijenja samo prijemom i prodajom. Popis robe na policama (stocktake) nismo uzeli.

## Šta nismo uzeli

Obje aplikacije imaju automatsku naplatu s kartice, aplikaciju za članove, rezervaciju termina i otvaranje vrata. Ništa od toga ne pravimo. Članovi kod nas nemaju nalog, teretana nema treninga ni termina, a ulaz kontroliše recepcioner.

## Izvori

Stranice su otvorene 11.12.2026.

- Gymdesk, Member Profile: https://docs.gymdesk.com/en/help/docs/member-profile
- Gymdesk, Front Desk Mode: https://docs.gymdesk.com/en/help/docs/front-desk-mode
- GymMaster, How to Give a Member a Membership: https://www.gymmaster.com/help/help_how_to_give_a_member_a_membership/
- GymMaster, Member Denied Entry: https://www.gymmaster.com/help/help_member_denied_entry/
- GymMaster, Make Sale via Point of Sale: https://www.gymmaster.com/help/help_make_sale_pos/
- GymMaster, Update Stock Levels: https://www.gymmaster.com/help/help_adding_product_stock_to_gymmaster/
