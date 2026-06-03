# research-projects

A collection of research and project work spanning data science, ML, NLP, and game AI. Each project is self-contained with its own code, report, and documentation.

---

## Projects

### [Global Food Loss Prediction](./global-food-loss-prediction/)

> Big Data Analytics | Python | scikit-learn | Random Forest

Predicting food loss percentages across 158 countries using a 25-year FAO dataset.
Achieved **R² = 0.706** with Random Forest vs **0.113** baseline (Linear Regression).

**Stack:** Python, pandas, scikit-learn, matplotlib, seaborn
**Dataset:** 30,301 records · 158 countries · 2000–2024

---

### [Mitigating Factual Hallucinations in LLMs via RAG](./rag-hallucination-mitigation/)

> Python | NLP | LLM Systems | Retrieval-Augmented Generation

Analysed RAG as a grounding mechanism for LLMs; compared Naïve RAG, Self-RAG, and Modular RAG across factual accuracy benchmarks (30–92%) and evaluated hierarchical retrieval architectures (PageIndex, HiRAG) to address grounded hallucinations.

**Stack:** Python, LangChain, LlamaIndex, FAISS, RAGAS

---

### [Complex Systems — Game AI (Unity)](./complex-systems-game-ai/)

> Complex Systems | Game AI | C# | Unity 2022 | Pathfinding | ACO

A 3-part Unity game AI project implementing A* pathfinding, multi-agent delivery coordination, and Ant Colony Optimisation with velocity-based collision avoidance — all built from scratch in C# without NavMesh.

**Stack:** Unity 2022 LTS, C#, URP

---

## Structure

Each project follows this layout:

```
project-name/
├── notebook/       # Jupyter notebooks (data science projects)
├── scripts/        # Source code (game / system projects)
├── report/         # Research report (PDF)
├── figures/        # Charts and visualisations
├── data/           # Dataset (not committed — see project README)
└── README.md
```

---

## Author

**Luniva Shrestha**
