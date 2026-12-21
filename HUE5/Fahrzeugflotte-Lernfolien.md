---
marp: true
theme: default
paginate: true
size: 16:9
style: |
  section {
    font-family: Arial, sans-serif;
    font-size: 22px;
    padding: 38px 48px;
  }
  h1 {
    color: #174a70;
    font-size: 1.45em;
    margin-bottom: 0.35em;
  }
  h2 {
    color: #174a70;
    font-size: 1.08em;
    margin-bottom: 0.25em;
  }
  pre {
    font-size: 0.67em;
    line-height: 1.1;
    margin: 0.35em 0;
  }
  code {
    color: #12466b;
  }
  .quiz {
    border-top: 2px solid #8ab3ce;
    margin-top: 0.35em;
    padding-top: 0.3em;
    font-size: 0.69em;
    line-height: 1.15;
  }
  .key {
    color: #174a70;
    font-weight: bold;
    font-size: 0.78em;
  }
---

# Teil A · Warum reicht `Sort()` nicht?

- `List<string>.Sort()` funktioniert: `string` kann sich selbst vergleichen.
- `Transportmittel` hat keine eingebaute Vergleichsregel.
- Mit zwei Fahrzeugen löst `flotte.Sort()` eine `InvalidOperationException` aus.

```csharp
flotte.Sort();
// InvalidOperationException:
// Failed to compare two elements in the array.
```

`Transportmittel` implementiert nicht `IComparable`; `Sort()` kennt daher keinen Standardvergleich.

<div class="quiz"><strong>1 · Warum scheitert `List<Transportmittel>.Sort()`?</strong><br>
A) Die Liste muss leer sein<br>
B) `Transportmittel` hat keinen Standardvergleich<br>
C) `Sort()` funktioniert nur mit Zahlen<br>
D) Namen dürfen keine Leerzeichen enthalten<br>
E) `List<T>` kann nicht sortieren</div>

---

# Teil B · Nach Teilnamen suchen

- `foreach` prüft jedes Fahrzeug: lineare Suche; ohne Treffer gibt es `n` `Contains`-Aufrufe.
- `Contains` findet Teilnamen; `OrdinalIgnoreCase` ignoriert Groß-/Kleinschreibung.
- `Trim()` entfernt Leerzeichen am Rand; leere Suchbegriffe vorher abfangen.

```csharp
foreach (Transportmittel fahrzeug in flotte)
{
    if (fahrzeug.Name.Contains(suchbegriff,
            StringComparison.OrdinalIgnoreCase))
        treffer.Add(fahrzeug);
}
return treffer;
```

<div class="quiz"><strong>2 · Was findet die Suche mit „dro“?</strong><br>
A) Nur exakt „dro“<br>
B) Nichts, weil die Großschreibung anders ist<br>
C) „Drohne A“<br>
D) Nur Fahrzeuge mit Namenlänge 3<br>
E) Die Suche sortiert die Flotte</div>

---

# Teil C · Mit eigenem Comparer sortieren

- `List<T>.Sort()` braucht eine Vergleichsregel. `Transportmittel` hat keine eingebaute.
- Ein eigener `IComparer<Transportmittel>` vergleicht die Namen.
- `Compare(x, y) < 0`: `x` kommt vor `y`.
- Ohne Comparer scheitert `flotte.Sort()` mit `InvalidOperationException`.

```csharp
public class TransportmittelNameComparer
    : IComparer<Transportmittel>
{
    public int Compare(Transportmittel? x, Transportmittel? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return StringComparer.OrdinalIgnoreCase.Compare(x.Name, y.Name);
    }
}
flotte.Sort(new TransportmittelNameComparer());
```

<div class="quiz"><strong>3 · Was bedeutet ein negatives Compare-Ergebnis?</strong><br>
A) `x` wird vor `y` einsortiert<br>
B) `y` wird vor `x` einsortiert<br>
C) Die Namen sind gleich<br>
D) Die Liste wird gelöscht<br>
E) Der Vergleich ist fehlgeschlagen</div>

---

# Teil D · Speichern, Laden und Hinzufügen

- `Sort()` ordnet die Liste im Speicher.
- Beim Speichern wird die Array-Reihenfolge mitgeschrieben; beim Laden wird sie wiederhergestellt.
- `Add()` hängt ein Fahrzeug hinten an. Danach ist die Liste nicht automatisch sortiert.
- Nach dem Neustart findet die Suche `Taxi 1` auch mit dem Begriff `taxi`.

```csharp
flotte.Sort(new TransportmittelNameComparer());
FlotteSpeichern(flotte);

// Später: FlotteLaden(flotte);
flotte.Add(neuesFahrzeug); // ans Ende
```

<div class="quiz"><strong>4 · Was passiert nach Sort() und anschließendem Add()?</strong><br>
A) Das neue Fahrzeug wird automatisch einsortiert<br>
B) Die Liste wird geleert<br>
C) Das Fahrzeug wird ans Ende angefügt<br>
D) Das Fahrzeug wird sofort gespeichert<br>
E) `Add()` löst immer eine Ausnahme aus</div>

---

# Teil C · Ordinal-Vergleich und Abschlussquiz

`Ordinal` vergleicht Zeichenwerte. Bei den Beispielen gilt: `T` = 84, `c` = 99.

```csharp
StringComparer.Ordinal.Compare("Taxi 1", "citybike"); // < 0
StringComparer.OrdinalIgnoreCase.Compare("Taxi 1", "citybike");
```

Bei `Ordinal` steht `citybike` nach den Namen mit großem Anfangsbuchstaben. Für die Flotte ist `OrdinalIgnoreCase` gewünscht.

<div class="quiz"><strong>5 · Wo steht „citybike“ bei Ordinal-Sortierung?</strong><br>
A) Vor allen Namen mit Großbuchstaben<br>
B) Nach den großgeschriebenen Beispielen: `c` (99) ist größer als `T` (84)<br>
C) Immer an erster Stelle<br>
D) Die Reihenfolge hängt von der Namenslänge ab<br>
E) Ordinal ignoriert Groß-/Kleinschreibung</div>

<p class="key">Lösungsschlüssel: 1B · 2C · 3A · 4C · 5B</p>
