# 🌿 EcoCodeLab: Validador de Eficiencia Algorítmica con Reporte de Impacto Digital

> *"Optimizar el código no es solo una buena práctica de ingeniería; es un acto de responsabilidad ambiental."*

## 📑 Tabla de Contenidos
1. [Descripción del Proyecto](#1-descripción-del-proyecto)
2. [Arquitectura y Estructura](#2-arquitectura-y-estructura)
3. [Requisitos del Entorno](#3-requisitos-del-entorno)
4. [Guía de Instalación y Ejecución](#4-guía-de-instalación-y-ejecución)
5. [Fundamentación Técnica (El "Porqué")](#5-fundamentación-técnica-el-porqué)
6. [Transversalización y ODS](#6-transversalización-y-ods)
7. [Entregables y Criterios de Evaluación](#7-entregables-y-criterios-de-evaluación)
8. [Autores](#8-autores)

---

## 1. Descripción del Proyecto
**EcoCodeLab** es una aplicación de consola diseñada para medir, comparar y documentar el rendimiento de distintos enfoques de programación. En el ámbito académico, es común desarrollar programas funcionales sin evaluar su complejidad algorítmica ni su consumo real de recursos. Esta herramienta cierra esa brecha, permitiendo a los estudiantes visualizar cómo la elección de un algoritmo (ej. $O(n^2)$ vs $O(n \log n)$) impacta directamente en el tiempo de CPU y, por ende, en la **huella de carbono digital** (gCO2).

## 2. Arquitectura y Estructura
El proyecto sigue una arquitectura en capas simplificada para aplicaciones de consola, promoviendo la separación de responsabilidades (SoC):

```text
EcoCodeLab/
├── 📄 EcoCodeLab.sln                      
├── 📁 EcoCodeLab.Console/                 
│    ├── 📁 Models/      # [CV2] Estructuras de datos (struct) y validación
│    ├── 📁 Core/        # [CV1] Lógica algorítmica, benchmarking y métricas
│    ├── 📁 Data/        # [CV3] Persistencia (CSV/TXT) y gestión de archivos
│    ├── 📁 UI/          # Interfaz de usuario (consola) y validación de entradas
│    └── 📄 Program.cs   # Punto de entrada y orquestador
├── 📄 README.md         
└── 📄 .gitignore        