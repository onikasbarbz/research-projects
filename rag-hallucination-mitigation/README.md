# Mitigating Factual Hallucinations in LLMs via RAG

> Python | NLP | LLM Systems | Retrieval-Augmented Generation | Information Retrieval

An analytical research paper examining Retrieval-Augmented Generation (RAG) as a grounding mechanism to reduce factual hallucinations in Large Language Models.

---

## Overview

This research analyses how RAG architectures reduce hallucinations in LLMs by anchoring generation to retrieved external knowledge. The paper benchmarks three RAG paradigms and evaluates advanced hierarchical retrieval approaches.

**Key finding:** RAG-augmented pipelines improve factual accuracy from ~30% (ungrounded baseline) to ~92% (best hierarchical configuration) on factual QA benchmarks.

---

## Research Scope

### RAG Paradigms Compared

| Paradigm | Description | Accuracy Range |
|---|---|---|
| Naïve RAG | Basic retrieve-then-generate pipeline | ~30–55% |
| Self-RAG | Model decides when and what to retrieve | ~60–75% |
| Modular RAG | Pluggable retrieval + reranking components | ~70–85% |

### Hierarchical Retrieval Architectures

- **PageIndex** — document-level indexing with page-aware chunking
- **HiRAG** — hierarchical retrieval with multi-level context aggregation
- Both evaluated against grounded hallucination benchmarks (cases where retrieved context exists but generation diverges)

---

## Key Concepts Covered

- Types of hallucination: intrinsic vs extrinsic, grounded vs ungrounded
- Retrieval strategies: dense vs sparse, BM25 vs embedding-based
- Chunking and indexing strategies for long-document RAG
- Evaluation metrics: faithfulness, answer relevancy, context recall
- Failure modes: context overload, retrieval drift, passage conflicts

---

## Files

```
rag-hallucination-mitigation/
├── report/
│   └── rag-hallucination-mitigation-report.pdf   # Full research paper
└── README.md
```

---

## Stack / Tools Referenced

- Python (conceptual implementations)
- LangChain, LlamaIndex (RAG frameworks discussed)
- OpenAI GPT, LLaMA (base models evaluated)
- RAGAS (evaluation framework)
- FAISS / ChromaDB (vector stores)

---

## Author

**Luniva Shrestha**
