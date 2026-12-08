
 <div align="center">

# ☄️ ASTEROID WATCH

### Explore the Solar System. Discover Asteroids. Understand Their Potential Hazards.

**An Interactive 2D Solar System Visualization Powered by Computer Graphics and Data Analysis.**

![Project Status](https://img.shields.io/badge/Status-In%20Development-orange?style=for-the-badge)
![Language](https://img.shields.io/badge/Language-C%23-purple?style=for-the-badge&logo=csharp)
![Framework](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![Platform](https://img.shields.io/badge/Platform-Windows-blue?style=for-the-badge&logo=windows)

</div>

---

## 🌌 1. About The Project

**Asteroid Watch** is an interactive desktop application that combines Computer Graphics and Data Analysis to create a visual exploration of the Solar System and Near-Earth Asteroids (NEAs).

The project aims to transform astronomical data into an interactive visual experience, allowing users to explore celestial objects, understand their characteristics, and investigate factors related to their potential hazards.

By integrating graphical visualization with scientific data analysis, Asteroid Watch makes complex astronomical information easier to understand and explore.

### 🎯 Main Objectives

- Visualize a simplified 2D model of the Solar System.
- Represent the Sun, planets, and selected asteroids graphically.
- Apply fundamental Computer Graphics algorithms.
- Simulate the movement of celestial objects.
- Analyze asteroid datasets and extract meaningful information.
- Explore asteroid characteristics and potential hazard indicators.
- Connect scientific data with interactive graphical representations.

---

## 🪐 2. Project Preview

<div align="center">

**The Solar System — Conceptual Visualization**

![Solar System](https://images.unsplash.com/photo-1614730321146-b6fa6a46bcb4?w=1200)

*Conceptual reference image. Not an actual application screenshot.*

</div>

### What Will Users Be Able To Do?

- Explore the Solar System through a 2D graphical interface.
- Observe planetary positions and orbital paths.
- Explore selected asteroids.
- Select celestial objects to view their information.
- Examine asteroid measurements and characteristics.
- Understand the relationship between astronomical data and potential hazards.

---

## 🧩 3. Main Project Components

The project consists of two major components.

### 🎨 A. Computer Graphics

This component focuses on creating and rendering the Solar System.

| Feature | Description |
|---|---|
| 2D Coordinate System | Positioning objects using X and Y coordinates. |
| Drawing Primitives | Drawing points, lines, circles, and polygons. |
| Shape Filling | Applying colors and filling geometric objects. |
| Transformations | Translation, rotation, and scaling. |
| Animation | Simulating celestial body movement. |
| Orbital Paths | Visualizing simplified planetary and asteroid orbits. |
| Interaction | Selecting and exploring graphical objects. |

### 🔬 B. Data Analysis

This component focuses on exploring astronomical datasets.

| Feature | Description |
|---|---|
| Data Collection | Obtaining asteroid information from reliable sources. |
| Data Cleaning | Handling missing values and preparing the dataset. |
| Exploratory Data Analysis | Understanding distributions and relationships. |
| Statistical Analysis | Examining asteroid characteristics. |
| Data Visualization | Presenting analytical results through charts and graphics. |
| Hazard Indicators | Exploring relevant measurements associated with asteroid hazards. |

---

## 🔄 4. System Workflow

The following diagram illustrates the intended system workflow.

```mermaid
flowchart TD
    A["Start Asteroid Watch"] --> B["Load Solar System Scene"]
    B --> C["Render Celestial Objects"]
    C --> D["Display Interactive 2D Visualization"]
    D --> E["User Selects an Object"]
    E --> F{"Object Type?"}
    F -->|"Planet"| G["Display Planet Information"]
    F -->|"Asteroid"| H["Retrieve Asteroid Data"]
    H --> I["Analyze Asteroid Attributes"]
    I --> J["Display Measurements and Indicators"]
    G --> D
    J --> D
```

---

## 🖥️ 5. Technology Stack

### Application Development

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 10 | Application framework |
| Windows Forms | Desktop graphical interface |
| System.Drawing.Graphics | 2D rendering |
| Visual Studio | Development environment |
| Git & GitHub | Version control |

### Data Analysis

The data analysis environment and libraries will be finalized based on the selected dataset and implementation requirements.

Potential tools include:

- Python
- NumPy
- Pandas
- Matplotlib
- Jupyter Notebook

---

## 🚀 6. Astronomical Data Sources

The project intends to use reliable astronomical data sources.

### NASA / JPL Resources

**1. NASA Center for Near-Earth Object Studies (CNEOS)**

https://cneos.jpl.nasa.gov/

Provides information and resources related to Near-Earth Objects and their close approaches.

**2. NASA/JPL Small-Body Database**

https://ssd.jpl.nasa.gov/tools/sbdb_lookup.html

Provides orbital and physical information about small Solar System bodies.

**3. NASA Open APIs**

https://api.nasa.gov/

Provides access to NASA datasets and services.

The final dataset and integration method will be documented once selected and implemented.

---

## 📊 7. Asteroid Data Analysis

The project may investigate several asteroid attributes, depending on the selected dataset.

| Attribute | Description |
|---|---|
| Asteroid Name | Object designation or name. |
| Estimated Diameter | Approximate physical size. |
| Relative Velocity | Velocity relative to Earth during an approach. |
| Miss Distance | Distance between the asteroid and Earth during a close approach. |
| Close Approach Date | Date of a recorded or predicted close approach. |
| Orbit Information | Available orbital measurements. |
| Hazard Classification | Source-provided classification, when available. |

### Intended Data Analysis Pipeline

```mermaid
flowchart LR
    A["Raw Dataset"] --> B["Data Inspection"]
    B --> C["Data Cleaning"]
    C --> D["Exploratory Analysis"]
    D --> E["Statistical Analysis"]
    E --> F["Data Visualization"]
    F --> G["Integration with Application"]
```

> **Scientific Note:** An asteroid's proximity, diameter, and velocity alone do not establish an impact probability. Any hazard-related indicator must be clearly distinguished from official NASA/JPL classifications and supported by documented assumptions.

---

## 🎮 8. Interactive Visualization

The intended interface will provide an interactive environment for exploring celestial objects.

### Planned Interactions

- Zoom in and out.
- Explore the Solar System.
- Select planets and asteroids.
- Display object information.
- Observe simplified orbital motion.
- Navigate between visualization and data information.

### Interaction Cycle

```mermaid
flowchart TD
    A["User Input"] --> B["Input Processing"]
    B --> C["Scene Update"]
    C --> D["Rendering"]
    D --> E["Display Updated Scene"]
    E --> A
```

---

## 📁 9. Project Structure

Current repository structure:

```text
Computer-Graphics-/
│
├── AsteroidWatch/
│   │
│   ├── AsteroidWatch.csproj
│   ├── Program.cs
│   ├── Form1.cs
│   ├── Form1.Designer.cs
│   │
│   ├── bin/
│   └── obj/
│
└── README.md
```

The structure will be expanded as the application grows, with separate folders for graphics, celestial objects, data processing, and application logic.

---

## ⚙️ 10. Installation & Setup

### Requirements

- Windows operating system.
- .NET 10 SDK.
- Visual Studio 2022 or compatible development environment.
- Git.

### Clone the Repository

```bash
git clone https://github.com/ohanna725/Computer-Graphics-.git
```

### Navigate to the Project

```bash
cd Computer-Graphics-/AsteroidWatch
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Application

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

---

## 🗺️ 11. Development Roadmap

The project is being developed incrementally.

### Phase 1 — Graphics Fundamentals

- [x] Create the GitHub repository.
- [x] Initialize the .NET Windows Forms project.
- [x] Configure the drawing surface.
- [x] Draw polygon outlines.
- [x] Fill polygons with colors.
- [x] Implement additional drawing primitives.
- [x] Draw circles and other celestial shapes.
- [x] Apply geometric transformations.

### Phase 2 — Solar System Visualization

- [ ] Draw the Sun and planets.
- [ ] Create orbital paths.
- [ ] Position celestial objects.
- [ ] Implement animation.
- [ ] Add interactive object selection.

### Phase 3 — Data Collection & Analysis

- [ ] Select the final asteroid dataset.
- [ ] Inspect and clean the data.
- [ ] Perform exploratory data analysis.
- [ ] Analyze asteroid characteristics.
- [ ] Create statistical visualizations.
- [ ] Document the data sources.

### Phase 4 — System Integration

- [ ] Connect asteroid data with graphical objects.
- [ ] Display asteroid information.
- [ ] Integrate analytical indicators.
- [ ] Improve the user interface.
- [ ] Test and validate the application.

---

## ⚠️ 12. Scientific Scope & Limitations

Asteroid Watch is an educational and academic project.

The visualization may simplify orbital distances, object sizes, and celestial motion to improve readability and performance.

The application is not intended to replace official astronomical monitoring systems or provide independent impact predictions.

Any hazard-related information must include its source, assumptions, and limitations.

For authoritative information, refer to NASA/JPL resources.

---

## 📚 13. References

- [NASA CNEOS](https://cneos.jpl.nasa.gov/)
- [NASA/JPL Small-Body Database](https://ssd.jpl.nasa.gov/tools/sbdb_lookup.html)
- [NASA Open APIs](https://api.nasa.gov/)
- [.NET Documentation](https://learn.microsoft.com/dotnet/)
- [Windows Forms Documentation](https://learn.microsoft.com/dotnet/desktop/winforms/)

---

<div align="center">

# ☄️ ASTEROID WATCH

**Turning Astronomical Data Into an Interactive Visual Experience.**

*Computer Graphics × Data Analysis × Space Exploration*

</div>
