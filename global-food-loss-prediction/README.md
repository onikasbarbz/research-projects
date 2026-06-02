# Global Food Loss Prediction using Big Data & ML

> Predicting food loss percentages across 158 countries using a 25-year FAO dataset and machine learning.

---

## Overview

Food loss is a critical global challenge affecting food security, economies, and the environment. This project applies big data analytics and machine learning to the [FAO Food Loss and Waste Database](https://www.fao.org/platform-food-loss-waste/flw-data/en/) to identify patterns, high-risk supply chain stages, and key predictors of food loss — and ultimately to build a model that predicts food loss percentage from contextual features.

**Key result:** Random Forest Regressor achieved **R² = 0.706**, compared to a Linear Regression baseline of **R² = 0.113**.

---

## Dataset

| Property | Value |
|---|---|
| Source | FAO Food Loss and Waste Database |
| Records | 30,301 |
| Countries | 158 |
| Time span | 2000–2024 (25 years) |
| Target variable | `loss_percentage` |
| Features | Country, commodity, year, food supply stage, activity |

The dataset covers food loss across the full supply chain — from harvest through processing, storage, transport, and retail. It is **not included** in this repo due to size. Download it directly from the [FAO platform](https://www.fao.org/platform-food-loss-waste/flw-data/en/) and place the CSV in the `/data` folder.

---

## Project Structure

```
global-food-loss-prediction/
├── notebook/
│   └── food_loss_prediction.ipynb   # Full end-to-end ML pipeline
├── report/
│   └── food_loss_prediction_report.pdf  # IEEE-format research report
├── figures/                         # Output charts and visualizations
├── data/                            # Place dataset CSV here (not committed)
├── requirements.txt                 # Python dependencies
└── README.md
```

---

## Methodology

### 1. Data Loading & Inspection
- Loaded 30,301-record FAO CSV dataset
- Inspected shape, columns, datatypes, and missing values

### 2. Data Cleaning & Preprocessing
- Removed duplicate rows (30,301 → 30,121 records)
- Standardized text columns (`country`, `region`, `commodity`, `activity`, `food_supply_stage`)
- Imputed missing `loss_percentage` and `loss_quantity` with median values
- Filled categorical nulls with `'Unknown'`
- Dropped low-value or high-cardinality columns: `reference`, `url`, `m49_code`, `cpc_code`
- Label-encoded all categorical features for ML

### 3. Exploratory Data Analysis (EDA)
- Top countries by average food loss (Australia & New Zealand, Haiti, Gabon)
- Top commodities by loss rate (Snails, Grapefruit Juice, Pork)
- Food loss by supply chain stage — **Post-Harvest (19.8%)** and **Households (15.4%)** are the worst stages
- Yearly trend analysis (2000–2024)
- Correlation heatmap

### 4. Machine Learning
- **Features:** commodity, activity, food_supply_stage, country, year, loss_quantity
- **Target:** `loss_percentage`
- **Train/test split:** 80/20
- **Models trained:**
  - Linear Regression (baseline)
  - Random Forest Regressor (100 estimators)

### 5. Evaluation
| Metric | Linear Regression | Random Forest |
|---|---|---|
| R² Score | 0.113 | **0.706** |
| MAE | — | Lower |
| RMSE | — | Lower |

### 6. Feature Importance
Top predictors identified by Random Forest:
1. Commodity type
2. Activity
3. Country

---

## Results & Insights

- **Post-harvest and household stages** account for the highest food loss rates
- **Commodity type** is the strongest single predictor of food loss percentage
- Random Forest captured complex non-linear interactions between features that Linear Regression could not
- The model can be used to flag high-risk country-commodity-stage combinations for intervention

---

## How to Run

### Prerequisites
- Python 3.8+
- Jupyter Notebook or [Google Colab](https://colab.research.google.com/)

### Setup

```bash
# Clone the repo
git clone https://github.com/YOUR_USERNAME/research-projects.git
cd research-projects/global-food-loss-prediction

# Install dependencies
pip install -r requirements.txt
```

### Dataset
1. Download the FAO Food Loss dataset from: https://www.fao.org/platform-food-loss-waste/flw-data/en/
2. Save the CSV as `data/Data.csv`

### Running the Notebook

**Locally:**
```bash
jupyter notebook notebook/food_loss_prediction.ipynb
```

**On Google Colab:**
1. Upload the notebook to your Google Drive
2. Update the data path in Cell 2 to your Drive path:
   ```python
   df = pd.read_csv('/content/drive/MyDrive/YOUR_PATH/Data.csv')
   ```

---

## Requirements

See `requirements.txt` for the full list. Key libraries:

| Library | Purpose |
|---|---|
| `pandas` | Data loading, cleaning, manipulation |
| `numpy` | Numerical operations |
| `scikit-learn` | ML models, preprocessing, evaluation |
| `matplotlib` | Visualizations |
| `seaborn` | Statistical plots |

---

## Author

**Luniva Shrestha**
Student ID: 2408028
Big Data Analytics — Herald College Kathmandu

---

## License

This project is for academic and portfolio purposes. Dataset credit: [FAO Food Loss and Waste Database](https://www.fao.org/platform-food-loss-waste/flw-data/en/).
