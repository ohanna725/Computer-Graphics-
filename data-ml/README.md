# Data and Machine Learning (data-ml)

This folder contains the data analysis and the machine learning model for **Asteroid Watch**, which predicts whether a near-Earth asteroid is hazardous.

## Files

| File | What it is |
|---|---|
| `01_eda.ipynb` | Exploratory data analysis (EDA) |
| `02_cleaning.ipynb` | Data cleaning |
| `cleaned_data.csv` | Cleaned data, one row per asteroid (33,511 rows) |
| `cleaning_notes.md` | Short summary of the cleaning decisions |
| `03_preprocessing_and_modeling.ipynb` | Preprocessing, model comparison, tuning, and final evaluation |
| `model.joblib` | The final trained Decision Tree |
| `predictions.json` | Predictions for 60 test asteroids, read by the graphics application |

## Dataset

Kaggle: "NASA - Nearest Earth Objects (1910-2024)". The original file has 338,199 rows, where each row is one observation of an asteroid, so the same asteroid appears many times. We grouped the rows by `neo_id` to get one row per asteroid (33,511 asteroids). The raw file is not stored here.

Target: `is_hazardous` (31,018 safe, 2,493 hazardous, about 7.4%).

## Pipeline

1. **EDA:** missing values, correlations, distributions, class balance.
2. **Cleaning:** removed rows with missing values, merged the min and max diameter into `diameter_avg`, dropped constant columns, and grouped by asteroid.
3. **Feature transformations:** `log10` for the diameter and `sqrt` for velocity and distance (chosen by comparing skewness).
4. **Features used by the model:** `log_diameter_avg`, `sqrt_velocity_mean`, `sqrt_miss_distance_min`, `observations`.
5. **Split:** 80% train and 20% test (stratified, `random_state=42`).
6. **Scaling:** `StandardScaler`, fit on the train set only (used for KNN and Naive Bayes).
7. **Imbalance:** SMOTE on the train set only (for KNN), and class weights (for the tree).

## Results (hazardous class, test set of 6,703 asteroids)

| Model | Recall | Precision | F1 |
|---|---|---|---|
| Naive Bayes | 0.36 | 0.52 | 0.42 |
| KNN (no balancing) | 0.62 | 0.79 | 0.69 |
| KNN (SMOTE, half balance) | 0.83 | 0.52 | 0.64 |
| KNN (SMOTE, full balance) | 0.85 | 0.47 | 0.61 |
| **Decision Tree (depth 4, class weight 1:4)** | **0.78** | **0.68** | **0.73** |

- The depth and the class weight of the tree were chosen with 5-fold cross-validation on the train set.
- A Random Forest was also tested with cross-validation. It did not beat the single tree (F1 0.744 vs 0.740), so we kept the simpler tree.
- Final confusion matrix on the test set: 6,020 safe correct, 184 false alarms, 110 hazardous missed, 389 hazardous found.
- We evaluate with recall, precision, and F1 on the hazardous class, because accuracy is misleading on imbalanced data.

## Using the model

```python
import joblib
model = joblib.load("model.joblib")
# input columns, in this order (no scaling needed for the tree):
# log_diameter_avg, sqrt_velocity_mean, sqrt_miss_distance_min, observations
```

## predictions.json

A list of 60 asteroids taken from the test set (20 predicted hazardous and 40 predicted safe). Each item has:

| Field | Meaning |
|---|---|
| `id` | Asteroid id (`neo_id`) |
| `name` | Asteroid name |
| `diameter_km` | Average estimated diameter, in km |
| `velocity_kmh` | Mean relative velocity, in km/h |
| `miss_distance_km` | Closest miss distance, in km |
| `hazardous_prediction` | The model's prediction (true or false) |
| `confidence` | Confidence of the prediction, in percent |
| `actual_hazardous` | The real label from the dataset |
