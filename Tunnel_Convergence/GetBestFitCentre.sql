 InputCheck AS
(
    SELECT COUNT(*) AS InputCount
    FROM IDs
),
LatestResults AS
(
    SELECT
        r.Point_ID,
        r.Easting,
        r.Northing,
        r.Height,
        r.Epoch,
        ROW_NUMBER() OVER
        (
            PARTITION BY r.Point_ID
            ORDER BY r.Epoch DESC
        ) AS rn
    FROM dbo.Results r
    INNER JOIN IDs ids
        ON ids.Point_ID = r.Point_ID
    WHERE r.Epoch >= DATEADD(HOUR, -6, GETDATE())
),
P AS
(
    SELECT
        p.ID AS Point_ID,
        CAST(lr.Easting  AS float) AS E,
        CAST(lr.Northing AS float) AS N,
        CAST(lr.Height   AS float) AS H,
        lr.Epoch
    FROM dbo.Points p
    INNER JOIN LatestResults lr
        ON lr.Point_ID = p.ID
       AND lr.rn = 1
),
M AS
(
    SELECT
        Point_ID,
        E,
        N,
        H,
        Epoch,
        AVG(E) OVER () AS E0,
        AVG(N) OVER () AS N0
    FROM P
),
L AS
(
    SELECT
        Point_ID,
        E,
        N,
        H,
        Epoch,
        E0,
        N0,
        E - E0 AS U,
        N - N0 AS V,
        POWER(E - E0, 2) + POWER(N - N0, 2) AS Q
    FROM M
),
S AS
(
    SELECT
        ic.InputCount,
        COUNT(L.Point_ID) AS FoundCount,

        MAX(L.E0) AS E0,
        MAX(L.N0) AS N0,
        AVG(L.H) AS Centre_H,

        MIN(L.Epoch) AS Oldest_Epoch_Used,
        MAX(L.Epoch) AS Newest_Epoch_Used,

        SUM(L.U) AS Su,
        SUM(L.V) AS Sv,
        SUM(L.U * L.U) AS Suu,
        SUM(L.U * L.V) AS Suv,
        SUM(L.V * L.V) AS Svv,

        -SUM(L.U * L.Q) AS B1,
        -SUM(L.V * L.Q) AS B2,
        -SUM(L.Q)       AS B3
    FROM InputCheck ic
    LEFT JOIN L
        ON 1 = 1
    GROUP BY
        ic.InputCount
),
D AS
(
    SELECT
        *,
        (
            Suu * (Svv * FoundCount - Sv * Sv)
          - Suv * (Suv * FoundCount - Sv * Su)
          + Su  * (Suv * Sv         - Svv * Su)
        ) AS Det
    FROM S
),
C AS
(
    SELECT
        *,
        CASE
            WHEN InputCount BETWEEN 3 AND 8
             AND FoundCount = InputCount
             AND ABS(Det) > 1E-12 THEN
            (
                B1  * (Svv * FoundCount - Sv * Sv)
              - Suv * (B2  * FoundCount - Sv * B3)
              + Su  * (B2  * Sv         - Svv * B3)
            ) / Det
        END AS A,

        CASE
            WHEN InputCount BETWEEN 3 AND 8
             AND FoundCount = InputCount
             AND ABS(Det) > 1E-12 THEN
            (
                Suu * (B2  * FoundCount - Sv * B3)
              - B1  * (Suv * FoundCount - Sv * Su)
              + Su  * (Suv * B3         - B2 * Su)
            ) / Det
        END AS B,

        CASE
            WHEN InputCount BETWEEN 3 AND 8
             AND FoundCount = InputCount
             AND ABS(Det) > 1E-12 THEN
            (
                Suu * (Svv * B3 - B2 * Sv)
              - Suv * (Suv * B3 - B2 * Su)
              + B1  * (Suv * Sv - Svv * Su)
            ) / Det
        END AS F
    FROM D
),
R AS
(
    SELECT
        *,
        -A / 2.0 AS Centre_U,
        -B / 2.0 AS Centre_V,

        CASE
            WHEN A IS NOT NULL
             AND B IS NOT NULL
             AND F IS NOT NULL
             AND POWER(A, 2) / 4.0 + POWER(B, 2) / 4.0 - F >= 0 THEN
                SQRT(POWER(A, 2) / 4.0 + POWER(B, 2) / 4.0 - F)
        END AS Radius
    FROM C
)
SELECT
    p.CentreName,

    ROUND(E0 + Centre_U, 4) AS Centre_Easting,
    ROUND(N0 + Centre_V, 4) AS Centre_Northing,
    ROUND(Centre_H, 4) AS Centre_Height_Average,

    ROUND(Radius, 4) AS BestFit_Radius,

    ROUND(QA.Radius_RMS_Residual, 4) AS Radius_RMS_Residual,
    ROUND(QA.Max_Abs_Radius_Residual, 4) AS Max_Abs_Radius_Residual,

    Oldest_Epoch_Used,
    Newest_Epoch_Used,
    DATEDIFF(MINUTE, Oldest_Epoch_Used, Newest_Epoch_Used) AS EpochSpread_Minutes,

    CASE
        WHEN InputCount < 3 THEN 'ERROR: enter at least 3 point IDs'
        WHEN InputCount > 8 THEN 'ERROR: enter no more than 8 point IDs'
        WHEN FoundCount = 0 THEN 'ERROR: no observations found within last 6 hours'
        WHEN FoundCount <> InputCount THEN 'ERROR: one or more points have no observations within last 6 hours'
        WHEN FoundCount < 3 THEN 'ERROR: fewer than 3 valid points available within last 6 hours'
        WHEN Det IS NULL OR ABS(Det) <= 1E-12 THEN 'ERROR: points are collinear or too close to solve'
        WHEN Radius IS NULL THEN 'ERROR: radius could not be calculated'
        ELSE 'OK'
    END AS Status,

    InputCount,
    FoundCount
FROM R
CROSS JOIN Parameters P
OUTER APPLY
(
    SELECT
        SQRT(AVG(POWER(X.RadiusResidual, 2))) AS Radius_RMS_Residual,
        MAX(ABS(X.RadiusResidual)) AS Max_Abs_Radius_Residual
    FROM
    (
        SELECT
            SQRT
            (
                POWER(L.U - R.Centre_U, 2)
              + POWER(L.V - R.Centre_V, 2)
            ) - R.Radius AS RadiusResidual
        FROM L
        WHERE R.Radius IS NOT NULL
    ) X
) QA;