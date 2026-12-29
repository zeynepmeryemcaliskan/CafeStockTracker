# Cafe Stock & Recipe Tracker

CPE 317 Visual Programming · Term Project · Karabük University · Fall 2026

**Group members:** Zeynep Meryem Çalışkan · Rümeysa Karaşahin · Zeynep Bostancı · Yağmur Sert

A Windows Forms desktop application for a café. Every menu item has a **recipe**
(e.g. *Latte = 18 g coffee + 200 ml milk + 1 cup*). When a cashier completes a sale,
the raw material stock is decreased **automatically and atomically**, and when a raw
material falls to its critical level the sales screen shows a **warning**.

![Sales screen with critical stock warning](screenshots/06-sales-critical-warning.png)

## Features

| Screen | What it does |
|---|---|
| **1. Login** | Two roles: *Manager* and *Cashier*. Passwords are stored as salted SHA-256 hashes. After 3 wrong attempts the app closes. |
| **2. Sales** | Product cards are created at run time from the database; category chips filter them. Each card shows the price and a stock bar with how many can still be made (green / amber ≤ 10 / red ≤ 3, disabled at 0). Cart with +1 / −1 / remove / clear, live total, *Complete sale*. |
| **3. Products & Recipes** | Add / update / delete products; define the recipe as raw material + amount lines. |
| **4. Raw Material Stock** | Current amount, unit, critical level, stock entry, movement history. Critical rows are red. |
| **5. Reports** | Revenue, receipt count, average receipt, today's revenue, best sellers, and a chart: raw material consumption / daily revenue / best sellers. |

Extra feature from the spec: **"how many lattes can we make with this stock?"** —
`Product.MakeableCount()` is shown on every sales card (stock bar) and in the product list.

## Course topics shown in the project

| Topic (spec) | Where |
|---|---|
| Abstract class + inheritance + polymorphism | `Models/Staff.cs` — `abstract Staff` → `Manager`, `Cashier`; the main menu asks `CanManageProducts`, `CanViewReports` … instead of comparing role strings |
| **struct** | `Models/RecipeItem.cs` — `readonly struct RecipeItem` (small, fixed, value-like → struct, Week 3–4 rule of thumb) |
| **enum** | `Models/Unit.cs` — `enum Unit { Gram, Milliliter, Piece }`, bound to a ComboBox with `Enum.GetValues` |
| **event / delegate** | `Logic/SaleService.cs` — `delegate CriticalStockHandler`, `event CriticalStock`; `Forms/SaleForm.cs` subscribes (`+=`) and unsubscribes (`-=`) |
| **Many-to-many + junction table** | `Recipes (ProductId, RawMaterialId, Amount)` with a composite primary key — `Data/Db.cs` |
| **Transaction** (sale + stock decrease together) | `Data/SaleRepo.cs` — `BeginTransaction` → receipt, lines, stock updates, movements → `Commit`, or `Rollback` on any error |
| **Chart control** | `Forms/ReportForm.cs` — `Series`, `SeriesChartType.Column/SplineArea`, `Points.AddXY` (Week 13 final checklist) |
| **GDI+ and custom controls** | `Forms/CustomControls.cs` — icons drawn with `DrawLines`/`DrawArc`/`DrawBezier`; `CardButton : Control, IButtonControl`, `HeaderBand : Panel`, `KpiLabel : Label` override `OnPaint` (Week 11 graphics) |
| Custom exception | `Models/InsufficientStockException.cs` — thrown inside the transaction, causes the rollback |
| Forms · Models · Data structure | Week 7 architecture (+ `Logic` for business rules) |

### Week 13 "Seven habits" checklist

| Habit | Applied |
|---|---|
| 1. Parameterized queries | Every query uses `@parameters` + `AddWithValue`; zero user input concatenated into SQL (test T5: SQL injection login fails) |
| 2. Password hashing — SHA-256 + salt | `Data/Password.cs`, random 16-byte salt per user (test T6) |
| 3. Input validation | `ErrorProvider` on every form, `decimal.TryParse` for prices (accepts `65,50` and `65.5`), `NumericUpDown` for amounts, duplicate-name checks |
| 4. Never an empty catch | Every `catch` shows a message and/or logs; the logger's own catch writes to the debugger |
| 5. Separation of concerns | `Forms` (UI) → `Logic` (rules, events) → `Data` (SQL) ; `Models` shared |
| 6. Configuration | Connection string, café name, login attempt limit, log path, demo mode in `App.config` |
| 7. Logging | `Data/Logger.cs` → `logs\app.log` (logins, sales, critical stock, all errors with stack trace) |

## Database

SQLite file `cafe.db`, created with sample data on first run (`Db.Initialize()`).

```
Staff          (Id, Username UNIQUE, FullName, Role, PasswordHash, Salt)
RawMaterials   (Id, Name UNIQUE, Unit, CurrentAmount >= 0, CriticalLevel)
Products       (Id, Name UNIQUE, Price > 0, Category, Active)
Recipes        (ProductId FK, RawMaterialId FK, Amount > 0, PK(ProductId, RawMaterialId))   ← junction table
Sales          (Id, Date, StaffId FK, Total)
SaleLines      (Id, SaleId FK, ProductId FK, Quantity > 0, UnitPrice)
StockMovements (Id, RawMaterialId FK, Date, Amount (+ entry / − sale), Type, SaleId FK, Note)
```

Design decisions:
- **The sale price is copied into `SaleLine.UnitPrice`**, so old reports stay correct after a price change.
- **A product that was sold is never deleted**, only hidden (`Active = 0`); a never-sold product is deleted and its recipe rows go with `ON DELETE CASCADE`.
- **A raw material used in a recipe cannot be deleted** — checked in the form and guarded by the FOREIGN KEY in the database.
- **Stock can never go below zero**: `UPDATE … SET CurrentAmount = CurrentAmount - @m WHERE Id = @id AND CurrentAmount >= @m`; if no row is updated, `InsufficientStockException` is thrown and the whole sale is rolled back.
- **Every stock change leaves a trace** in `StockMovements` — the consumption chart is built from these rows.

## Project structure

```
CafeStockTracker/
├── App.config                connection string + settings
├── Program.cs                login → main menu → log out loop
├── Models/                   Staff, Manager, Cashier, Product, RawMaterial,
│                             RecipeItem (struct), Sale, SaleLine, Unit (enum),
│                             InsufficientStockException
├── Logic/                    SaleService (event CriticalStock), LoginService, Validation
├── Data/                     Db (schema + seed), StaffRepo, ProductRepo, RawMaterialRepo,
│                             SaleRepo (transaction), ReportRepo, Password, Logger
└── Forms/                    LoginForm, MainForm, SaleForm, ProductForm, RawMaterialForm,
                              ReportForm, Theme (shared colors), CustomControls (icons,
                              CardButton, HeaderBand, KpiLabel, StatusPill)
```

## How to run

1. Open `CafeStockTracker.sln` in Visual Studio 2022 (.NET desktop development workload, .NET Framework 4.8).
2. NuGet restores `Microsoft.Data.Sqlite` automatically. The project targets **x64** (required for the SQLite native library).
3. Press **F5**. On first run `cafe.db` is created next to the exe with one week of sample sales.

| User | Password | Role |
|---|---|---|
| `admin` | `admin123` | Manager — all screens |
| `cashier` | `cash123` | Cashier — sales only |

To start over with fresh sample data, close the app and delete `bin\…\cafe.db`.

**Demo mode** (`DemoMode` in `App.config`, on by default): the sample sales are created for the last seven days.
When the app starts on a later day than the last sale, the old file is renamed to `cafe-<date>-<time>.backup.db` and
a new `cafe.db` with fresh sample data is created, so *Today's revenue* is never empty in a demo.
On the same day your data is kept. For real use set `DemoMode` to `false`; then the data is never replaced.

**Quick demo of the critical stock event:** the sample data leaves 2080 ml of milk (critical level 2000 ml),
so selling one Latte opens the red warning.

## Controls used

Form (modal dialogs, `DialogResult`), Label, TextBox (`UseSystemPasswordChar`), Button (category chips created at run time
with `Tag`), custom controls `CardButton` (product cards created at run time with `Tag`), `HeaderBand`, `KpiLabel`, `StatusPill`, ComboBox (`DropDown` and `DropDownList`, bound to an enum and to a list), NumericUpDown,
DateTimePicker, DataGridView (bound to `BindingList<T>` and `DataTable`, row coloring), GroupBox, Panel,
FlowLayoutPanel, ErrorProvider, ToolTip, MessageBox (Yes/No confirmations), Chart.

## Validation rules

| Field | Rule |
|---|---|
| Login | name and password required; 3 wrong attempts → app closes (limit in App.config) |
| Product name | required, unique (case-insensitive) |
| Category | required (choose or type a new one) |
| Price | `TryParse`, > 0 and ≤ 100 000, `65,50` and `65.5` both accepted |
| Recipe | at least one raw material; amount > 0; the same raw material once (re-adding updates the amount) |
| Raw material | name required and unique; unit from the enum, locked once the raw material is in use; critical level ≥ 0 |
| Stock entry | amount > 0 |
| Cart | a product is added only if the WHOLE cart still fits in the stock (shared raw materials are summed) |
| Delete | Yes/No confirmation; sold products are hidden, used raw materials cannot be deleted |
| Report | start date ≤ end date |

## Tests

All tests were run on a fresh database by a separate test program that calls the real classes and
drives the real forms (not part of this repository). **43 / 43 passed** (23 logic + 20 UI);
the screenshots below were taken during the UI run.

| # | Test | Result |
|---|---|---|
| T1 | Sample data: 2 users, 8 raw materials, 9 products, 45 sales | ✅ |
| T2 | `admin` login → `Manager`, all rights | ✅ |
| T3 | `cashier` login → `Cashier`, sales only | ✅ |
| T4 | 3 wrong passwords → locked | ✅ |
| T5 | SQL injection `' OR '1'='1` as name and password → rejected | ✅ |
| T6 | Passwords stored as salted SHA-256, salts differ per user | ✅ |
| T7 | Sale of 2 Latte → milk −400 ml, coffee −36 g, cups −2 | ✅ |
| T8 | Sale writes 1 receipt, 1 line, 3 stock movements, total 130 TL | ✅ |
| T9 | Cart larger than stock → `InsufficientStockException`, **nothing saved** (rollback verified on all tables) | ✅ |
| T10 | Milk falls below critical → `CriticalStock` event raised for *Milk* | ✅ |
| T11 | "How many lattes?" = minimum over the recipe | ✅ |
| T12 | Stock entry +5000 ml → amount and movement row | ✅ |
| T13 | Add product with a 2-line recipe → 2 junction rows | ✅ |
| T14 | Update product → recipe replaced, new price | ✅ |
| T15 | Delete never-sold product → product and recipe rows deleted (cascade) | ✅ |
| T16 | Delete sold product → hidden (`Active = 0`), name kept for reports | ✅ |
| T17 | Raw material used in a recipe → cannot be deleted | ✅ |
| T18 | Direct DELETE of such a raw material → FOREIGN KEY error | ✅ |
| T19 | Price: `65,50` ✓ `65.5` ✓ `abc` ✗ `-5` ✗ `0` ✗ empty ✗ | ✅ |
| T20 | Report revenue = `SUM(Total)` | ✅ |
| T21 | Report consumption = sum of stock movements | ✅ |
| T22 | Best sellers sorted by quantity | ✅ |
| T23 | Log file written | ✅ |
| U1 | Login with empty fields → ErrorProvider on both boxes | ✅ |
| U2 | Wrong password → "Attempts left: 2" | ✅ |
| U3 | Cashier menu → only the *Sales* card enabled | ✅ |
| U13 | Cashier menu → locked cards say "Manager only", today's KPI cards hidden | ✅ |
| U4 | Manager menu → all cards enabled | ✅ |
| U14 | Manager menu → KPI cards (today's revenue, critical count) match the database | ✅ |
| U15 | Every product card: stock bar text and color = `MakeableCount` (green / amber ≤ 10 / red ≤ 3) | ✅ |
| U16 | Empty cart → hint shown, *Complete Sale* disabled | ✅ |
| U17 | Category chip *Tea* shows only tea, *All* shows all 9 products again | ✅ |
| U5 | Cart 2 Latte + Espresso + Cookie = 210 TL | ✅ |
| U6 | Complete sale → cart emptied, "Sale #N completed" pill, critical stock banner for milk | ✅ |
| U7 | Select Mocha → 4 recipe lines | ✅ |
| U8 | Save empty product with price `abc` → errors on name, price, recipe | ✅ |
| U9 | Critical row painted red, movement history listed, header says "1 at critical level" | ✅ |
| U10 | Stock entry from the form → milk above critical, header says "0 at critical level" | ✅ |
| U18 | Report KPI card revenue = database | ✅ |
| U11 | Consumption chart has one column per raw material | ✅ |
| U12 | Daily revenue chart = 7 points, spline area | ✅ |
| U19 | Out of stock (cookies = 0) → card disabled, "Out of stock", click adds nothing | ✅ |
| U20 | Sales screen refreshed 400 times → no window-handle leak (old cards are disposed) | ✅ |

## Visual redesign (v2)

Only the `Forms` folder changed in v2; `Logic`, `Data` and `Models` stayed the same.

| What | Where |
|---|---|
| One palette (espresso / coffee / caramel / cream), hover and pressed colors on every button, disabled buttons greyed out, outlined secondary buttons | `Forms/Theme.cs` |
| Icons drawn with GDI+ lines (cup, tea glass, cookie, clipboard, box, chart, cart, warning …) — no image files and no emoji font needed | `Forms/CustomControls.cs` → `IconPainter` |
| `CardButton` — owner-drawn card button (rounded corners, shadow, hover lift, keyboard focus, `IButtonControl`), used for menu tiles and product cards | `Forms/CustomControls.cs` |
| `HeaderBand` header band on every screen; `Theme.AddHeaderBand` adds it to the older screens without rewriting their layout | `Forms/CustomControls.cs`, `Forms/Theme.cs` |
| `KpiLabel` summary cards ("caption\nvalue"), `StatusPill` rounded status pill, `RoundedPanel` | `Forms/CustomControls.cs` |
| Login: brand panel + form | `LoginForm` |
| Main menu: today's revenue / receipts / critical count (manager only), icon tiles, status pill | `MainForm` |
| Sales: category filter chips, product cards with price and a stock bar (green / amber ≤ 10 / red ≤ 3), empty-cart hint, total box, sale confirmation pill, critical banner with icon | `SaleForm` |
| Reports: KPI cards, softer chart colors, spline-area daily revenue | `ReportForm` |
| Grids: taller rows, alternating rows, no vertical lines, caramel header | `Theme.Grid` |

## Language and number format

The course language is English, so everything is in English: the screens and messages, the sample data,
the class, method, table and column names, and the log file. `Program.Main` sets the `en-GB` culture, so
amounts and dates look the same on every Windows (`210.00 TL`, `22/12/2026`), also on a Turkish one.
Prices may still be typed as `65,50` or `65.50`.

## Screenshots

| | |
|---|---|
| ![Login](screenshots/01-login.png) Login | ![Wrong password](screenshots/02-login-error.png) Wrong password |
| ![Manager menu](screenshots/03-main-manager.png) Manager menu with KPI cards | ![Cashier menu](screenshots/04-main-cashier.png) Cashier menu |
| ![Cart](screenshots/05-sales-cart.png) Cart | ![Critical stock](screenshots/06-sales-critical-warning.png) Critical stock event |
| ![Category](screenshots/14-sales-category.png) Category filter | ![Out of stock](screenshots/15-sales-out-of-stock.png) Out of stock card |
| ![Recipe](screenshots/07-product-recipe.png) Product & recipe | ![Validation](screenshots/08-product-validation.png) Validation |
| ![Stock](screenshots/09-stock.png) Raw material stock | ![Stock entry](screenshots/10-stock-entry.png) Stock entry |
| ![Consumption](screenshots/11-report-consumption.png) Consumption chart | ![Revenue](screenshots/12-report-revenue.png) Daily revenue |
| ![Best sellers](screenshots/13-report-best-sellers.png) Best sellers | |

## AI usage

This project was developed with the help of an AI assistant (Claude). The topic, screens,
class structure and database tables come from our project specification; the AI helped to
write the code following the course slides (Forms · Models · Data structure from Week 7,
transactions from Week 10–11, the Week 13 security checklist and Chart steps) and to write
the tests. The application was run and tested on a fresh database (see *Tests*). Bugs found by testing and fixed: sample data ran out of milk
and left a half-filled database; cart buttons were pushed off-screen by bottom anchors in a
docked panel; emoji in menu buttons rendered as empty boxes (replaced by GDI+ icons in v2); '&' in
header titles was drawn as a keyboard-shortcut underline (fixed with `TextFormatFlags.NoPrefix`).

## Known limitations / future work

- Table management with open bills and loyalty points (extra features in the spec) are not implemented.
- Users cannot be added from the interface (two demo users are created on first run).
- A sale cannot be cancelled/refunded from the interface.
- Units are not converted (a recipe uses the raw material's own unit).
- Single computer, single SQLite file — no simultaneous use from several cash registers.
