```prompt
## Istruzioni EventStorming

### Scopo
- Fornire una guida pratica per ideare, facilitare e trasformare i risultati di un workshop di EventStorming in decisioni e artefatti utili (backlog, bounded contexts, contratti, design software).

### Cos'è EventStorming
- Tecnica collaborativa, visuale e ad alta energia per esplorare domini complessi tramite eventi di dominio.
- Nata in ambito Domain-Driven Design (DDD) per scoprire linguaggi, regole e confini semantici condivisi.
- Produce comprensione rapida, allineamento cross-funzionale e scelte architetturali più solide.

### Tipi di Workshop
1) Big Picture
	- Obiettivo: mappare il dominio end-to-end a livello alto, scoprire opportunità e problemi (hotspot).
	- Partecipanti: business, product, tech, supporto, compliance.
	- Output: mappa di eventi macro, value stream, hotspot, primi cluster e candidati Bounded Contexts.
2) Process Modeling
	- Obiettivo: dettagliare un processo specifico, cause→effetti, regole e varianti.
	- Output: catene evento–comando–aggregate, policies, scenari alternativi.
3) Design-Level
	- Obiettivo: modellare il software (aggregates, invariants, saghe, contratti tra contesti, read models).
	- Output: design candidato, messaggi/eventi pubblicati, API e vincoli operativi.

### Legenda Visuale (classica)
- Eventi di Dominio (arancione): fatti passati, irreversibili (es. "Ordine Confermato").
- Comandi (blu): intenzioni/azioni richieste (es. "Conferma Ordine").
- Aggregati/Entità (giallo): decisori che garantiscono invarianti; emettono eventi.
- Policy/Regola (viola): quando accade X, allora esegui Y (sincrona/asincrona), base per saghe.
- Attori/Personas (giallo): chi emette comandi o consuma viste.
- Sistemi esterni (rosa): integrazioni (ERP, pagamenti, logistica).
- Read Models/Vistes (verde): proiezioni ottimizzate per lettura/UX.
- Hotspot (rosso): ambiguità, rischi, costi, decisioni aperte.
- Bounded Context (cornici): confini semantici con linguaggio coerente.
- Timeline: flusso temporale da sinistra verso destra.

### Regole di Nominazione
- Eventi: linguaggio di business, al passato, senza dettagli tecnici.
- Comandi: verbi all'imperativo, chiari nello scopo (non nel come).
- Aggregati: centrati sulle invarianti; accesso e decisioni coerenti.
- Policy: specificare trigger, azione, sincronia/asincronia e idempotenza.
- Evita: eventi CRUD generici, nomi UI-driven o tech-centrici, overload semantico.

### Fasi Tipiche di una Sessione
1) Allineamento su scopo e perimetro; definire la timeline.
2) Storming libero di eventi (quantità prima di qualità).
3) Sequenziamento e catene causa→effetto.
4) Aggiungere comandi e attori (chi chiede cosa e perché ora?).
5) Identificare aggregati e invarianti (dove si decide?).
6) Aggiungere policies, sistemi esterni e modalità (sync/async, retries, SLAs).
7) Evidenziare hotspot, varianti, errori e edge cases.
8) Clusterizzare; proporre e discutere Bounded Contexts.
9) Slicing: definire thin slices di valore, dipendenze e priorità.
10) Consolidare: foto/mappa digitale, backlog, glossary, decision log, azioni.

### Heuristics per Bounded Contexts
- Ubiquitous Language: separa zone con significati diversi per gli stessi termini.
- Coesione: raggruppa ciò che cambia per gli stessi motivi e con regole condivise.
- Autonomia: minimizza coupling e chatty communication tra contesti.
- Linee del valore: allinea ai value stream/capabilities.
- Context Map: relazioni upstream/downstream, Customer–Supplier, Conformist, ACL, Open Host, Published Language.

### Saghe, Orchestrazione e Coreografia
- Saga: coordinamento di transazioni distribuite tramite eventi/policy.
- Orchestrazione: coordinatore centrale invia comandi; più controllo, più coupling.
- Coreografia: attori reagiscono agli eventi; meno coupling, maggiore emergenza.
- Scegli in base a: complessità, osservabilità, consistenza, responsabilità.

### Dal Modello al Software (DDD  CQRS/ES)
- Event-driven: eventi come contratti stabili e meccanismo di integrazione.
- Aggregates: garantiscono invarianti; emettono eventi in risposta ai comandi.
- CQRS e Read Models: separa scritture (consistenza) da letture (performance/UX).
- Event Sourcing: audit completo e time-travel con costi di complessità.
- Contratti inter-context: versionamento, compatibilità, outbox, idempotenza, tracciabilità.

### Anti-pattern Comuni
- Partire da UI o database; eventi CRUD senza semantica di business.
- Assenza di stakeholder di business; workshop solo IT.
- Aggregati onniscienti o anemici; confini vaghi.
- Nessun output consolidato; conoscenza che evapora.

### Facilitazione
- Preparazione: scopo, agenda, strumenti (stickies/muri lunghi o Miro/Mural/FigJam), legenda condivisa.
- Regole d'ingaggio: tutti contribuiscono, "yes, and", catturare hotspot, time-box per fase.
- Remoto: cursori visibili, protocollo interventi, breakout, salvataggi frequenti.

### Output Attuabili
- Mappa eventi–comandi–aggregati–policies con hotspot.
- Elenco Bounded Contexts candidati e Context Map.
- Backlog di thin slices con rischi/assunti.
- Glossario (Ubiquitous Language) e decision log.
- Contratti iniziali (eventi pubblicati, API, SLA, modalità sync/async).

### Template Minimale di Modellazione
- Timeline end-to-end del processo.
- Eventi (arancione) al passato, granulari ma significativi.
- Comandi (blu) e Attori (verde); motivazioni e pre-condizioni.
- Aggregati (giallo) con invarianti principali.
- Policy (viola) con trigger e azione (sync/async, retries).
- Sistemi esterni (rosa) e viste (marrone chiaro).
- Hotspot (rosso), alternative, errori, SLAs.
- Slicing e Bounded Contexts.

### Checklist Rapida
- [ ] Scopo/perimetro chiari, persone giuste presenti.
- [ ] Eventi al passato in linguaggio di business; catene causa→effetto chiare.
- [ ] Comandi, attori, pre/post condizioni esplicite.
- [ ] Aggregati e invarianti identificati.
- [ ] Policies e integrazioni mappate; sync/async, idempotenza, retry.
- [ ] Hotspot con owner e next-step.
- [ ] Bounded Contexts e relazioni chiariti.
- [ ] Thin slices prioritizzate; output consolidati.

### Domande Utili
- Cosa rende vero questo evento? Quale invariante stiamo proteggendo?
- Chi chiede questo comando e perché ora? Cosa succede se fallisce?
- Quali varianti o eccezioni esistono? Come si osservano e tracciano?
- Da quale contesto provengono i dati/termini? Hanno lo stesso significato altrove?
- È necessario orchestrare o basta coreografare? Quali trade-off accettiamo?

### Metriche di Successo
- Allineamento su linguaggio e flussi, riduzione ambiguità.
- Numero e qualità degli insight, hotspot chiusi/assegnati.
- Artefatti concreti pronti per la delivery (backlog, contratti, mappe).

### Prompt Operativo Riutilizzabile
Fornisci un EventStorming di livello [Big Picture | Process Modeling | Design-Level] per il seguente dominio. Produci:
1) Elenco eventi (arancione) al passato in linguaggio di business;
2) Catene causa→effetto con comandi (blu) e attori (verde);
3) Aggregati (giallo) con invarianti e decisioni;
4) Policies (viola) e integrazioni (rosa), specificando sync/async e idempotenza;
5) Hotspot (rosso) con rischi, assunti e domande aperte;
6) Proposte di Bounded Contexts e relazioni (Context Map);
7) 2–3 thin slices prioritizzate con dipendenze;
8) Glossario e decision log.
Verifica coerenza di naming, granularità eventi e copertura edge cases.

```
