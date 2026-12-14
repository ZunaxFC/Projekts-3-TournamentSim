

# 3.1 Klases un objekti
Participant ir dalībnieku klase, pēc kuras tiek veidoti atsevišķi objekti.
Enerģija tiek glabāta privātā Stats struktūrā.
GetEnergy() ļauj nolasīt enerģiju, bet ApplyPenalty() to samazina.

# 3.2 Mantošana
Captain, Presenter un TimeKeeper manto Participant klasi.
Katrai lomai ir sava ApplyPenalty() metode.
- Captain samazina sodu par 10.
- Presenter palielina sodu par 5.
- TimeKeeper palielina sodu par 10.

# 3.3 Signāli
Finished signāls paziņo, kad dalībnieks zaudē visu enerģiju.
TournamentManager saņem šo signālu un paziņo par dalībnieka izstāšanos.

# 3.4 Klases un Inspector
Obstacle klase izmanto GlobalClass un Export īpašības.
Katram šķērslim var iestatīt savu nosaukumu un soda vērtību.
Penalty nevar būt mazāks par 1.

# 3.5 Dalībnieka dati un bonusi
Stats ir struktūra, kas glabā Energy, MaxEnergy un Focus.
Heal() atjauno enerģiju, nepārsniedzot maksimumu.
Buff struktūra glabā pagaidu fokusa bonusus.
GetTotalFocus() aprēķina visu bonusu summu.

# 3.6 Noslēguma projekts
TournamentManager izveido trīs dalībniekus:
Anna – Captain (150 enerģija)
Jānis – Presenter (80 enerģija)
Ieva – TimeKeeper (100 enerģija)

Turnīrā tiek izmantoti trīs šķēršļi:
- Rinda pie printera – 20
- Pazūd internets – 12
- Pazudis marķieris – 8

Dalībnieks, kuram enerģija sasniedz 0, izstājas.
Turnīrs turpinās, līdz paliek viens uzvarētājs.

# Secinājumi
Projektā tika izmantotas C# klases, objekti,
mantošana, polimorfisms, signāli, struktūras
un saraksti.

Tika apgūta objektorientētā programmēšana
un tās izmantošana Godot vidē.

Uzvarētājs: Anna; kārtas: 12
