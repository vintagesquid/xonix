# Mielőtt
IDE: Visual Studio 2019                      
Settings: https://github.com/Goldfels/progpara_xonix/blob/master/Visual_Studio_2019_common_settings.vssettings

# Xonix

A hangyák kedvenc sportja a Xonix.

A játék lényege: az egyik csapatból egy kiválasztott hangya (a támadó) beszalad az ellenfél
(azaz területvédő) csapatának területére és visszatér a saját területére egy útvonalon.

Ha az ellenfél hangyái nem érnek hozzá vagy az útvonalához el ezalatt, akkor a beszaladó hangya útvonala
által lekerített területet az ellenfél hangyái elveszítik és a magányos hangya megkapja. Az azontúl
már az ő területe. A hangya újra és újra próbálkozhat, amíg el nem kapják (azaz, amíg hozzá nem ér egy ellenfél).

A hangya összesen annyi pontot szerez csapatának, amennyi terület-egységet az elkapásáig sikerült
lekerítenie. Lényeges szabály, hogy a területvédő csapat tagjai szemét bekötik, nem látnak,
mozgásuk véletlenszerű, de gyors. A területüket nem hagyhatják el. A védők területe
kezdetben egy téglalap, amely egy keskeny sávtól eltekintve az egész pályát betölti.

Illusztrációként lásd az alábbi videót:
https://www.youtube.com/watch?v=zJCbKPNEnF8

Készítsen egy C# nyelven írt alkalmazást VS2015 WindowsForm segítségével, amely a fenti
szabályok szerint lehetőséget ad a támadó hangya szerepének játszására. A következő
funkciókat valósítsa meg:
- a támadó hangya négy gomb segítségével, vagy az egér helyzetével irányítható
- a játék elején beállítható a nehézségi szint, azaz a védő hangyák sebessége
- a játék a támadó hangya elkapásáig tart, a végén írja ki a szerzett területpontot
- ezután a start gombbal a játék újraindítható

Az alkalmazás elkészítéséhez segítséget nyújt a melléklet. Amennyiben nem minden
információt talál meg a mellékletben, nézzen utána szakkönyvekben, illetve elektronikus
tananyagokban vagy kérjen tanácsot a gyakorlatvezetőjétől.
