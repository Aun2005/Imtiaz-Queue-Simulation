# 🛒 Imtiaz Super Store — Queue Simulation
### CS Assignment | Queue Simulation with 3 Servers (FIFO) | C# WinForms

---

## 📋 What This Simulates

A customer walks into **Imtiaz Super Store**, picks up items, and heads to the cashier.
There are **3 cashier servers (A, B, C)**. If all are busy, the customer waits in a **FIFO queue**.
As soon as any cashier becomes free, the next customer in line is served.

---

## 🚀 How to Run

### Prerequisites
- **Windows** (WinForms is Windows-only)
- **.NET 8 SDK** → https://dotnet.microsoft.com/download

### Steps
```bash
# 1. Navigate to the project folder
cd ImtiazQueueSimulation

# 2. Run the project
dotnet run

# OR build an executable first
dotnet build -c Release
# then run: bin\Release\net8.0-windows\ImtiazQueueSimulation.exe
```

---

## 🎮 Controls

| Button | Action |
|--------|--------|
| ▶ Start | Begin the simulation |
| ⏸ Pause | Pause / resume |
| ↺ Reset | Clear everything and start fresh |

| Slider | Effect |
|--------|--------|
| Speed (1×–10×) | How fast simulation time runs |
| Arrival (2s–15s) | Mean time between customer arrivals (exponential distribution) |

---

## 📊 Simulation Logic

| Concept | Detail |
|---------|--------|
| **Queue discipline** | FIFO — First In, First Out |
| **Number of servers** | 3 (Cashier A, B, C) |
| **Arrival distribution** | Exponential (`-λ · ln(1 - U)`) |
| **Service time** | Uniform random 4–14 simulation-seconds per customer |
| **Assignment rule** | First available server gets the next waiting customer |

---

## 🖥 UI Layout

```
┌─────────────────────────────────────────────────────────┐
│  HEADER: Title + Start/Pause/Reset + Speed + Arrival     │
├──────────┬──────────────────────────────┬────────────────┤
│  STATS   │   3 SERVER PANELS (A/B/C)    │   EVENT LOG    │
│          ├──────────────────────────────┤                │
│          │      WAITING QUEUE           │                │
└──────────┴──────────────────────────────┴────────────────┘
```

---

## 📁 File Structure

```
ImtiazQueueSimulation/
├── Program.cs          → Entry point
├── MainForm.cs         → Main window & layout
├── QueueSimulation.cs  → Core simulation engine
├── CashierServer.cs    → Server model (assign, complete, progress)
├── Customer.cs         → Customer model (arrival, wait, service times)
├── ServerPanel.cs      → Custom drawn server card UI
├── QueueChip.cs        → Waiting customer pill chip + particle effect
└── README.md           → This file
```

---

*Built for CS Queue Simulation Assignment*