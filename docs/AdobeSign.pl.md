# Dodatek Adobe Acrobat Sign – przewodnik konfiguracji

Dodatek wysyła załącznik elementu obiegu do podpisu w Adobe Acrobat Sign, śledzi postęp podpisywania i pobiera podpisany dokument z powrotem do elementu. Jedna akcja wysyła jeden załącznik. W Acrobat Sign wysłany załącznik staje się **umową** (agreement) – dodatek nazywa ją dokumentem, a jej identyfikator identyfikatorem dokumentu.

## Zanim zaczniesz

- Poproś administratora Acrobat Sign o **klucz integracji**, który pozwala odczytywać, zapisywać i wysyłać umowy (`agreement_read`, `agreement_write`, `agreement_send`). Operacja „Usuń dokumenty” wymaga dodatkowo `agreement_retention`. Zobacz [How to create an integration key](https://helpx.adobe.com/sign/kb/how-to-create-an-integration-key.html).
- Poproś administratora WEBCON o utworzenie **połączenia z usługą REST** do Acrobat Sign i zapisanie klucza integracji w jego polu **Client secret**. Pozostałe pola połączenia nie są używane. Połączenie wybierasz w każdej akcji, więc klucz jest przechowywany w jednym miejscu i można go wymienić bez edytowania akcji.
- Dodaj do formularza trzy tekstowe atrybuty formularza (mogą być ukryte): na identyfikator dokumentu, na identyfikator załącznika źródłowego i na status dokumentu. Korzystają z nich pozostałe akcje.
- Typowa konfiguracja: użyj akcji **Wyślij dokument do podpisu** na ścieżce, która wysyła dokument, pozwól akcji cyklicznej **Sprawdź status wszystkich dokumentów** przesuwać oczekujące elementy dalej, a na ścieżce sukcesu użyj akcji **Sprawdź status dokumentu** i po niej **Pobierz dokument**, aby zapisać podpisany plik w elemencie.

## Ustawienia wspólne

Każda akcja ma te ustawienia – bezpośrednio albo w grupie **Ustawienia API Adobe Acrobat Sign**:

- **Połączenie z Acrobat Sign** – połączenie z usługą REST, w którego polu **Client secret** zapisano klucz integracji.
- **Użyj serwera proxy** – zaznacz, jeśli Twoja organizacja łączy się z internetem przez serwer proxy (zapytaj administratora).

**Aktualizacja z WEBCON 2026 lub starszego:** Klucza integracji nie wpisuje się już w akcji. Akcje skonfigurowane we wcześniejszych wersjach zgłaszają błąd, dopóki nie wybierzesz w nich połączenia.

## Wyślij dokument do podpisu

Wysyła wybrany załącznik elementu do podpisu w Acrobat Sign. Osoby z listy podpisujących podpisują jedna po drugiej, w kolejności wierszy, i każda z nich dostaje e-mail z linkiem do podpisu. Dodaj akcję na ścieżce, po której dokument ma trafić do podpisu. Identyfikator dokumentu jest zapisywany na formularzu i potrzebują go pozostałe akcje.

- **Ustawienia API Adobe Acrobat Sign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Wybór załącznika**
  - **Tryb wyboru** – „Kategoria” wybiera załącznik według kategorii, „Zapytanie SQL” według zapytania przygotowanego przez administratora. Wysyłany jest tylko pierwszy pasujący załącznik.
  - **Tryb kategorii** – „ID” to jedna wybrana kategoria, „Brak” to załącznik bez kategorii, „Wszystkie” to pierwszy załącznik elementu.
  - **Identyfikator kategorii** – identyfikator kategorii załącznika do podpisu. Używany, gdy tryb kategorii to „ID”.
  - **Wyrażenie regularne** – opcjonalny filtr nazw plików, domyślnie `.*[.]pdf` (tylko pliki PDF). Nie jest używany w trybie kategorii „Wszystkie”.
  - **Zapytanie SQL** – używane tylko w trybie „Zapytanie SQL”. Powinno zwracać identyfikator jednego załącznika.
  - **Zapisz identyfikator załącznika źródłowego w atrybucie** – tekstowy atrybut formularza, w którym akcja zapisuje identyfikator wysłanego załącznika. Korzysta z niego akcja Pobierz dokument.
  - **Zapisz identyfikator wysłanego dokumentu w atrybucie** – tekstowy atrybut formularza, w którym akcja zapisuje identyfikator dokumentu.
- **Wybór odbiorców**
  - **Lista pozycji z podpisującymi** – lista pozycji na formularzu, na której każdy wiersz to jedna osoba podpisująca. Wskaż kolumny **Imię i nazwisko**, **E-mail** oraz opcjonalnie **Numer telefonu**. Każda osoba podpisująca musi mieć inne imię i nazwisko.
  - **Dodatkowa weryfikacja SMS** – zaznacz, aby podpisujący przed podpisaniem potwierdzali tożsamość kodem wysłanym na telefon. Wymaga numerów telefonów na liście.
  - **Kod kraju**, **Kod ISO kraju** – numer kierunkowy (np. `48`) i dwuliterowy kod (np. `PL`) kraju numerów telefonów podpisujących. Potrzebne tylko przy weryfikacji SMS.
- **Treść wiadomości**
  - **Temat** – nazwa dokumentu w Acrobat Sign i temat e-maila do podpisujących.
  - **Treść** – wiadomość do podpisujących.

## Wyślij dokument do podpisu osadzonego

Wysyła wybrany załącznik do podpisu przez jedną osobę, która podpisuje go od razu w przeglądarce – zwykle jest to bieżący użytkownik. Po wysłaniu dokumentu użytkownik trafia na stronę podpisu Acrobat Sign, a po podpisaniu wraca pod wskazany adres. Acrobat Sign nie wysyła e-maili dla takiego dokumentu. Akcję można dodać tylko na ścieżce, na przykład „Podpisz”, ponieważ przekierowuje ona użytkownika na stronę podpisu.

- **Ustawienia API Adobe Acrobat Sign**, **Wybór załącznika**, **Treść wiadomości** – tak samo jak w akcji [Wyślij dokument do podpisu](#wyślij-dokument-do-podpisu).
- **Wybór odbiorcy**
  - **Imię i nazwisko podpisującego**, **E-mail podpisującego** – dane osoby, która podpisze dokument. Możesz je wpisać albo pobrać z formularza.
  - **Numer telefonu podpisującego**, **Kod kraju**, **Kod ISO kraju** – potrzebne tylko przy weryfikacji SMS.
  - **Dodatkowa weryfikacja SMS** – zaznacz, aby podpisujący przed podpisaniem potwierdził tożsamość kodem wysłanym na telefon.
- **Adres URL formularza** – adres, pod który użytkownik wraca po podpisaniu, zwykle formularz elementu. Musi być dostępny z internetu.

## Wyślij przypomnienie

Wysyła e-mail z przypomnieniem do osób z listy podpisujących, na których podpis dokument właśnie czeka. Osoby, które już podpisały albo których kolej jeszcze nie nadeszła, nie dostają go. Dodaj akcję na przykład na ścieżce „Przypomnij” albo w akcji uruchamianej po upływie czasu w kroku, w którym element czeka na podpis. Akcja zgłasza błąd, gdy atrybut ze statusem jest pusty albo wskazuje, że dokument jest już podpisany, dlatego najpierw uruchom akcję **Sprawdź status dokumentu**.

- **Ustawienia API Adobe Acrobat Sign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne), a ponadto:
  - **Identyfikator dokumentu** – atrybut formularza z identyfikatorem dokumentu.
  - **Status** – atrybut formularza ze statusem dokumentu.
- **Wybór odbiorców**
  - **Lista pozycji z podpisującymi** – lista pozycji z osobami podpisującymi. Wskaż kolumnę **E-mail**.

## Sprawdź status dokumentu

Sprawdza bieżący status jednego dokumentu i zapisuje go w atrybucie formularza, na przykład aby pokazać go użytkownikowi albo użyć w warunku. Najczęstsze statusy to `OUT_FOR_SIGNATURE` (czeka na podpisy), `SIGNED` (podpisany przez wszystkich), `CANCELLED` (anulowany lub odrzucony) i `EXPIRED` (niepodpisany w terminie). Nie uruchamiaj akcji dla tego samego elementu częściej niż co kilka minut – Acrobat Sign ogranicza częstotliwość sprawdzania tego samego dokumentu.

- **Połączenie z Acrobat Sign**, **Użyj serwera proxy** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Identyfikator dokumentu** – atrybut formularza z identyfikatorem dokumentu.
- **Zapisz status w atrybucie** – atrybut formularza, w którym akcja zapisuje status.

## Sprawdź status wszystkich dokumentów

Akcja cykliczna, która sprawdza wszystkie elementy czekające na podpis we wskazanym kroku. Gdy dokument podpiszą wszyscy, przesuwa element ścieżką sukcesu; gdy podpisywanie zostanie anulowane albo wygaśnie – ścieżką błędu. Pozostałe elementy czekają do następnego uruchomienia. Dodaj ją do akcji cyklicznych procesu i uruchamiaj z umiarkowaną częstotliwością, na przykład co 15 minut – Acrobat Sign ogranicza częste sprawdzanie statusów.

- **Połączenie z Acrobat Sign**, **Użyj serwera proxy** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Sekcja obiegu**
  - **Identyfikator kroku** – identyfikator kroku, w którym elementy czekają na podpis.
  - **Identyfikator ścieżki sukcesu** – ścieżka dla elementów, których dokument podpisali wszyscy.
  - **Identyfikator ścieżki błędu** – ścieżka dla elementów, których podpisywanie zostało anulowane albo wygasło.
  - **Nazwa atrybutu z identyfikatorem dokumentu** – nazwa w bazie danych atrybutu formularza, w którym zapisano identyfikator dokumentu, na przykład `WFD_AttText1`. Znajdziesz ją we właściwościach atrybutu.
  - **Czas wykonania** – maksymalny czas działania w sekundach. Po jego upływie akcja kończy pracę, a pozostałe elementy są sprawdzane przy następnym uruchomieniu. Domyślnie 100.

## Pobierz dokument

Pobiera podpisany dokument z Acrobat Sign jako plik PDF i zapisuje go w załączniku, który został wysłany do podpisu – podpisany plik zastępuje oryginalny. Akcja działa tylko wtedy, gdy atrybut ze statusem ma wartość `SIGNED`, dlatego przed nią uruchom akcję **Sprawdź status dokumentu** albo użyj jej na ścieżce sukcesu akcji Sprawdź status wszystkich dokumentów po odświeżeniu statusu.

- **Ustawienia API Adobe Acrobat Sign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Ustawienia załącznika**
  - **Sufiks** – tekst dodawany do nazwy pliku, domyślnie `_sign` (na przykład `umowa.pdf` → `umowa_sign.pdf`). Zostaw puste, aby zachować nazwę pliku.
  - **Kategoria** – kategoria załączników dla podpisanego pliku: nazwa kategorii albo wartość w formacie `ID#Nazwa`. Zostaw puste, aby zachować kategorię.
  - **Identyfikator załącznika źródłowego** – atrybut formularza wskazany jako „Zapisz identyfikator załącznika źródłowego w atrybucie” w akcji, która wysłała dokument.
- **Parametry wejściowe**
  - **Identyfikator dokumentu** – atrybut formularza z identyfikatorem dokumentu.
  - **Status** – atrybut formularza ze statusem dokumentu.

## Usuń dokumenty lub anuluj podpisywanie

Zależnie od wybranej operacji akcja usuwa z Acrobat Sign dokumenty wysłane do podpisu albo anuluje podpisywanie. Użyj jej na przykład na ścieżce „Anuluj”.

- **Połączenie z Acrobat Sign**, **Użyj serwera proxy** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Identyfikator dokumentu** – atrybut formularza z identyfikatorem dokumentu.
- **Operacja**
  - „Usuń dokumenty” (domyślnie) – usuwa pliki dokumentu z Acrobat Sign. Konto Acrobat Sign musi zezwalać na retencję dokumentów, a klucz integracji wymaga uprawnienia `agreement_retention`.
  - „Anuluj podpisywanie” – anuluje podpisywanie. Dokument otrzymuje status `CANCELLED` i nikt nie może go już podpisać. Dokumentu, który podpisali już wszyscy, nie można anulować.
- **Powiadom odbiorców** – używane z operacją „Anuluj podpisywanie”. Zaznacz, aby Acrobat Sign poinformował podpisujących o anulowaniu podpisywania.
