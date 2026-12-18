# Orban RT Sender

Invia il testo **RadioText** ai processori **Orban** via telnet, leggendolo dal file testo aggiornato dalla regia. Pensato per funzionare in continuo su macchine sempre accese.

App WinForms in C# (.NET Framework 4.7.2), senza dipendenze esterne.

Pagina del progetto: **https://matte27brcst.github.io/Orban-RT-Sender/**

## Funzioni

- Connessione "hit & run": una connessione telnet breve per ogni cambio di testo (`RT=…` + `QUIT`).
- Controllo del file della regia ogni 2 secondi, con lettura condivisa: nessun blocco mentre la regia scrive.
- Allarme se il file non viene aggiornato da 5 minuti, con invio del testo di fallback (una sola volta, finché il file resta fermo).
- Log a video con orario, invii riusciti ed errori di rete.
- Configurazione salvata in `orbanRT-config.ini` nella cartella dell'eseguibile e caricata all'avvio.
- Avvio automatico del monitoraggio all'apertura del programma.

## Download

Scarica **[`release/orban-rt-sender.zip`](release/orban-rt-sender.zip)** (11 KB):

| File | Contenuto |
| --- | --- |
| `OrbanRT.exe` | Programma (Windows) |
| `OrbanRT.exe.config` | Configurazione .NET |
| `OrbanRT.exe.manifest` | Manifest Windows |
| `orbanRT-config.ini` | Configurazione di esempio: IP, porta, file, fallback |

Requisiti: Windows 10/11, .NET Framework 4.7.2.

## Come funziona

1. Inserisci **IP** e **porta** del processore Orban e seleziona il **file testo** aggiornato dalla regia.
2. Scrivi un testo di **fallback** per i casi di inattività.
3. Premi **Conneti e Avvia**.
4. Il programma controlla il file ogni 2 secondi: quando il contenuto cambia, apre una connessione telnet, invia `RT=…` e chiude.
5. Se il file non viene aggiornato per 5 minuti compare un allarme e viene inviato il testo di fallback.

## Configurazione

`orbanRT-config.ini` nella cartella dell'eseguibile:

```ini
IP=192.168.1.50
Port=23
File=C:\regia\radiottext.txt
Fallback=RT testo di fallback
```

I valori vengono salvati quando avvii o disconnetti il servizio e ricaricati all'apertura del programma.

## Sorgenti e build

Il progetto è pronto per Visual Studio 2022 con .NET Framework 4.7.2.

```
src/
├─ OrbanRT.slnx
├─ xbox_RT-48_46400.ico        icona sorgente
└─ OrbanRT/
   ├─ Form1.cs                 monitoraggio file, invio telnet, fallback, log
   ├─ Form1.Designer.cs        interfaccia WinForms
   ├─ Program.cs
   ├─ App.config
   ├─ OrbanRT.csproj
   └─ Properties/
```

Compilazione:

1. Apri `src/OrbanRT.slnx` (oppure `OrbanRT.csproj`) in Visual Studio 2022.
2. Compila in configurazione **Release**: l'eseguibile viene creato in `bin\Release\OrbanRT.exe`.
3. Copia accanto all'eseguibile `OrbanRT.exe.config`, `OrbanRT.exe.manifest` e `orbanRT-config.ini` (oppure usa lo ZIP in `release/`).

## Struttura del repository

```
Orban-RT-Sender/
├─ src/        sorgenti C# (WinForms, .NET Framework 4.7.2)
├─ release/    pacchetto compilato: orban-rt-sender.zip
└─ docs/       pagina del progetto (GitHub Pages)
```

## Link

- Sito: [realevirtuale.it](https://realevirtuale.it/software.html#orban)
- Autore: Matteo Rossi — RealeVirtuale
- Repository: https://github.com/matte27brcst/Orban-RT-Sender
