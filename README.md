# 👻 Ghost'n Castle

Gioco 2D sviluppato in Unity, dove un fantasma lancia incantesimi in un castello infestato.  
Movimento laterale e attacchi verticali contro nemici, con supporto desktop e mobile.

---

## 🎮 Comandi di Gioco

### 🎹 PC/Desktop
| Azione      | Comando                   |
|-------------|---------------------------|
| Muovi       | Frecce direzionali / A-D  |
| Attacca     | Spazio                    |

### 📱 Mobile
| Azione      | Comando Touch                          |
|-------------|-----------------------------------------|
| Muovi       | Tocca sul lato sinistro o destro della parte bassa dello schermo |
| Attacca     | Tocca la parte centrale dello schermo o la parte superiore dei lati |

---

## 🧭 Avvio da Editor

> ⚠️ **Importante:** se esegui il gioco da **Editor**, assicurati di aprire prima la **scena `Start`**.  
La scena iniziale gestisce la configurazione della difficoltà e altre dipendenze essenziali.  

---

## ⚙️ Gestione della Difficoltà

Il gioco utilizza un sistema centralizzato per la difficoltà tramite uno script singleton chiamato `DifficultyManager`.

### ✅ Funzionalità del `DifficultyManager`
- Imposta il cooldown degli attacchi
- Gestisce il numero di vite del character ad ogni livello
- Imposta il numero di nemici per livello

### Difficoltà consigliata

Modalità `Easy`
- 5 vite disponibili
- Meno nemici
- Cooldown attacchi minore

## ⚠️ Problemi Riscontrati

Durante il primo avvio dell'applicazione, nelle opzioni, il gamma e il volume partono a valore massimo.
È consigliato regolare entrambe le impostazioni a metà.