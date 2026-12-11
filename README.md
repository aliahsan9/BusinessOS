<img width="1783" height="2431" alt="sql-er-diagram" src="https://github.com/user-attachments/assets/fde87bea-17f6-4043-9d50-d182bf5c9870" />
# BusinessOS — AI-Powered Bu<svg xmlns="http://www.w3.org/2000/svg" role="img" aria-labelledby="diagram-title diagram-desc" viewBox="0 0 1783 2431" width="1783" height="2431">
  <title id="diagram-title">SQL entity relationships</title>
  <desc id="diagram-desc">15 tables. Arrows point from the foreign key to the referenced table.</desc>
  <defs><marker id="fk-arrow" markerWidth="7" markerHeight="7" refX="6" refY="3.5" orient="auto"><path d="M0 0L7 3.5L0 7Z" fill="#84604d"/></marker></defs>
  <style>text{font-family:system-ui,sans-serif}.table-name{fill:#fffdf7;font-size:15px;font-weight:650}.column{fill:#2f2824;font-size:12px}.type,.edge-name,.key{fill:#654b3e;font-size:11px}.key,.edge-name{font-weight:650}</style>
  <rect width="100%" height="100%" fill="#fcf8f3"/><g class="relationship" data-cardinality="1:1">
  <title>TenantId → Id</title>
  <polyline points="1288,145.9 1360.5,140.5 1566.8,1192.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1346.5" y="131.5" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1360.5" y="144.5" text-anchor="middle" class="edge-name">1:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>SubscriptionPlanId → Id</title>
  <polyline points="1288,238.5 1360.5,274.5 1433,238.5" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1346.5" y="265.5" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1360.5" y="278.5" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="1288,426 1360.5,426 1557.9,1192.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1346.5" y="417" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1360.5" y="430" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="1288,1566 1360.5,1566 1447.7,1480.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1346.5" y="1557" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1360.5" y="1570" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>ParentCategoryId → Id</title>
  <polyline points="964,1819.5 964,1819.5 1126,1711.5 1288,1603.5 1288,1603.5 1126,1711.5 1126,1711.5" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1112" y="1702.5" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1126" y="1715.5" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="819,1718.6 891.5,1746.5 1126,1746.5 1360.5,1746.5 1512.6,1480.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1112" y="1737.5" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1126" y="1750.5" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>CategoryId → Id</title>
  <polyline points="819,1593.9 891.5,1566 964,1566" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="877.5" y="1557" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="891.5" y="1570" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="1288,762 1360.5,762 1536.2,1192.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1346.5" y="753" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1360.5" y="766" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="1288,1904 1360.5,1904 1535.5,1480.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1346.5" y="1895" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1360.5" y="1908" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="819,1249.2 891.5,1279.3 1126,1279.3 1360.5,1279.3 1433,1297" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1112" y="1270.3" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1126" y="1283.3" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>CustomerId → Id</title>
  <polyline points="819,1117.4 891.5,1088.5 1005.3,930" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="877.5" y="1079.5" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="891.5" y="1092.5" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="350,2282.2 422.5,2286.5 657,2286.5 891.5,2286.5 1126,2286.5 1360.5,2286.5 1559.4,1480.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="877.5" y="2277.5" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="891.5" y="2290.5" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>OrderId → Id</title>
  <polyline points="350,2263.3 422.5,2259 615.2,1374" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="408.5" y="2250" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="422.5" y="2263" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>ProductId → Id</title>
  <polyline points="350,2215.8 422.5,2190.3 588.5,1812.3" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="408.5" y="2181.3" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="422.5" y="2194.3" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="819,2043.7 891.5,2068 1126,2068 1360.5,2068 1548.8,1480.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="1112" y="2059" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="1126" y="2072" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>SupplierId → Id</title>
  <polyline points="819,1930.4 891.5,1904 964,1904" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="877.5" y="1895" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="891.5" y="1908" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="342.6,2100.8 422.5,2162.8 657,2162.8 891.5,2162.8 1126,2162.8 1360.5,2162.8 1554.1,1480.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="877.5" y="2153.8" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="891.5" y="2166.8" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>PurchaseId → Id</title>
  <polyline points="350,1986.6 422.5,1989.3 495,1989.3" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="408.5" y="1980.3" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="422.5" y="1993.3" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>ProductId → Id</title>
  <polyline points="274.7,1860.8 422.5,1656.3 495,1656.3" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="408.5" y="1647.3" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="422.5" y="1660.3" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="350,1385.8 422.5,1404 657,1404 891.5,1404 1126,1404 1360.5,1404 1433,1383.2" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="877.5" y="1395" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="891.5" y="1408" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="1:1">
  <title>ProductId → Id</title>
  <polyline points="350,1201.1 422.5,1136.8 586.6,1500.3" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="408.5" y="1127.8" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="422.5" y="1140.8" text-anchor="middle" class="edge-name">1:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="350,955.7 422.5,960 657,960 891.5,960 1126,960 1360.5,960 1505.4,1192.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="877.5" y="951" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="891.5" y="964" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>ProductId → Id</title>
  <polyline points="350,819 422.5,762 616.1,1500.3" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="408.5" y="753" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="422.5" y="766" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>TenantId → Id</title>
  <polyline points="350,551.2 422.5,564 657,564 891.5,564 1126,564 1360.5,564 1551.3,1192.8" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="877.5" y="555" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="891.5" y="568" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>OrderId → Id</title>
  <polyline points="350,532.2 422.5,536.5 587.2,990" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="408.5" y="527.5" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="422.5" y="540.5" text-anchor="middle" class="edge-name">n:1</text></g><g class="relationship" data-cardinality="n:1">
  <title>CustomerId → Id</title>
  <polyline points="350,513.3 422.5,509 657,509 891.5,509 970.3,594" fill="none" stroke="#84604d" stroke-width="1.8" marker-end="url(#fk-arrow)"/>
  <rect x="643" y="500" width="28" height="18" rx="5" fill="#fffefc"/>
  <text x="657" y="513" text-anchor="middle" class="edge-name">n:1</text></g><g class="entity" data-entity="SubscriptionPlans" transform="translate(1433 26)">
  <title>SubscriptionPlans</title>
  <rect x="0" y="0" width="324" height="264" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">SubscriptionPlans</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>Name VARCHAR(100) NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key"></text>
      <text x="52" y="76" class="column">Name</text>
      <text x="218" y="76" class="type">VARCHAR(100)</text></g><g><title>Slug VARCHAR(50) NOT NULL</title>
      
      <text x="11" y="100" class="key"></text>
      <text x="52" y="100" class="column">Slug</text>
      <text x="218" y="100" class="type">VARCHAR(50)</text></g><g><title>MonthlyPrice NUMERIC(18,3) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">MonthlyPrice</text>
      <text x="218" y="124" class="type">NUMERIC(18,3)</text></g><g><title>AnnualPrice NUMERIC(18,3) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">AnnualPrice</text>
      <text x="218" y="148" class="type">NUMERIC(18,3)</text></g><g><title>MaxUsers INTEGER NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">MaxUsers</text>
      <text x="218" y="172" class="type">INTEGER</text></g><g><title>MaxProducts INTEGER NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">MaxProducts</text>
      <text x="218" y="196" class="type">INTEGER</text></g><g><title>MaxCustomers INTEGER NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">MaxCustomers</text>
      <text x="218" y="220" class="type">INTEGER</text></g><g><title>IsActive BOOLEAN NOT NULL</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">IsActive</text>
      <text x="218" y="244" class="type">BOOLEAN</text></g></g><g class="entity" data-entity="Tenants" transform="translate(1433 1192.8)">
  <title>Tenants</title>
  <rect x="0" y="0" width="324" height="288" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Tenants</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>Name VARCHAR(200) NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key"></text>
      <text x="52" y="76" class="column">Name</text>
      <text x="218" y="76" class="type">VARCHAR(200)</text></g><g><title>Slug VARCHAR(100) NOT NULL</title>
      
      <text x="11" y="100" class="key"></text>
      <text x="52" y="100" class="column">Slug</text>
      <text x="218" y="100" class="type">VARCHAR(100)</text></g><g><title>BusinessType VARCHAR(100) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">BusinessType</text>
      <text x="218" y="124" class="type">VARCHAR(100)</text></g><g><title>Email VARCHAR(256) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Email</text>
      <text x="218" y="148" class="type">VARCHAR(256)</text></g><g><title>Currency VARCHAR(8) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">Currency</text>
      <text x="218" y="172" class="type">VARCHAR(8)</text></g><g><title>Country VARCHAR(100) NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">Country</text>
      <text x="218" y="196" class="type">VARCHAR(100)</text></g><g><title>Status INTEGER NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">Status</text>
      <text x="218" y="220" class="type">INTEGER</text></g><g><title>CreatedAt TIMESTAMP NOT NULL</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">CreatedAt</text>
      <text x="218" y="244" class="type">TIMESTAMP</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      <rect x="1" y="252" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="268" class="key"></text>
      <text x="52" y="268" class="column">IsDeleted</text>
      <text x="218" y="268" class="type">BOOLEAN</text></g></g><g class="entity" data-entity="TenantSubscriptions" transform="translate(964 38)">
  <title>TenantSubscriptions</title>
  <rect x="0" y="0" width="324" height="240" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">TenantSubscriptions</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>SubscriptionPlanId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">SubscriptionPlanId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>Status INTEGER NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">Status</text>
      <text x="218" y="124" class="type">INTEGER</text></g><g><title>BillingInterval INTEGER NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">BillingInterval</text>
      <text x="218" y="148" class="type">INTEGER</text></g><g><title>StartDate TIMESTAMP NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">StartDate</text>
      <text x="218" y="172" class="type">TIMESTAMP</text></g><g><title>CurrentPeriodEnd TIMESTAMP</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">CurrentPeriodEnd</text>
      <text x="218" y="196" class="type">TIMESTAMP</text></g><g><title>CancelAtPeriodEnd BOOLEAN NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">CancelAtPeriodEnd</text>
      <text x="218" y="220" class="type">BOOLEAN</text></g></g><g class="entity" data-entity="AspNetUsers" transform="translate(964 318)">
  <title>AspNetUsers</title>
  <rect x="0" y="0" width="324" height="216" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">AspNetUsers</text><g><title>Id VARCHAR(450) NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">VARCHAR(450)</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>FirstName VARCHAR(100) NOT NULL</title>
      
      <text x="11" y="100" class="key"></text>
      <text x="52" y="100" class="column">FirstName</text>
      <text x="218" y="100" class="type">VARCHAR(100)</text></g><g><title>LastName VARCHAR(100) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">LastName</text>
      <text x="218" y="124" class="type">VARCHAR(100)</text></g><g><title>Email VARCHAR(256)</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Email</text>
      <text x="218" y="148" class="type">VARCHAR(256)</text></g><g><title>IsActive BOOLEAN NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">IsActive</text>
      <text x="218" y="172" class="type">BOOLEAN</text></g><g><title>SecurityVersion INTEGER NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">SecurityVersion</text>
      <text x="218" y="196" class="type">INTEGER</text></g></g><g class="entity" data-entity="Categories" transform="translate(964 1458)">
  <title>Categories</title>
  <rect x="0" y="0" width="324" height="216" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Categories</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>ParentCategoryId UUID</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">ParentCategoryId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>Name VARCHAR(200) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">Name</text>
      <text x="218" y="124" class="type">VARCHAR(200)</text></g><g><title>Description VARCHAR(1000)</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Description</text>
      <text x="218" y="148" class="type">VARCHAR(1000)</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">IsDeleted</text>
      <text x="218" y="172" class="type">BOOLEAN</text></g><g><title>CreatedAt TIMESTAMP NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">CreatedAt</text>
      <text x="218" y="196" class="type">TIMESTAMP</text></g></g><g class="entity" data-entity="Products" transform="translate(495 1500.3)">
  <title>Products</title>
  <rect x="0" y="0" width="324" height="312" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Products</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>CategoryId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">CategoryId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>Name VARCHAR(200) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">Name</text>
      <text x="218" y="124" class="type">VARCHAR(200)</text></g><g><title>SKU VARCHAR(100) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">SKU</text>
      <text x="218" y="148" class="type">VARCHAR(100)</text></g><g><title>CostPrice NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">CostPrice</text>
      <text x="218" y="172" class="type">NUMERIC(18,2)</text></g><g><title>SalePrice NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">SalePrice</text>
      <text x="218" y="196" class="type">NUMERIC(18,2)</text></g><g><title>ReorderLevel NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">ReorderLevel</text>
      <text x="218" y="220" class="type">NUMERIC(18,2)</text></g><g><title>IsActive BOOLEAN NOT NULL</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">IsActive</text>
      <text x="218" y="244" class="type">BOOLEAN</text></g><g><title>RowVersion BYTEA</title>
      <rect x="1" y="252" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="268" class="key"></text>
      <text x="52" y="268" class="column">RowVersion</text>
      <text x="218" y="268" class="type">BYTEA</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      
      <text x="11" y="292" class="key"></text>
      <text x="52" y="292" class="column">IsDeleted</text>
      <text x="218" y="292" class="type">BOOLEAN</text></g></g><g class="entity" data-entity="Customers" transform="translate(964 594)">
  <title>Customers</title>
  <rect x="0" y="0" width="324" height="336" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Customers</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>FirstName VARCHAR(100) NOT NULL</title>
      
      <text x="11" y="100" class="key"></text>
      <text x="52" y="100" class="column">FirstName</text>
      <text x="218" y="100" class="type">VARCHAR(100)</text></g><g><title>LastName VARCHAR(100) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">LastName</text>
      <text x="218" y="124" class="type">VARCHAR(100)</text></g><g><title>Email VARCHAR(256) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Email</text>
      <text x="218" y="148" class="type">VARCHAR(256)</text></g><g><title>PhoneNumber VARCHAR(50) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">PhoneNumber</text>
      <text x="218" y="172" class="type">VARCHAR(50)</text></g><g><title>City VARCHAR(100) NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">City</text>
      <text x="218" y="196" class="type">VARCHAR(100)</text></g><g><title>Country VARCHAR(100) NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">Country</text>
      <text x="218" y="220" class="type">VARCHAR(100)</text></g><g><title>CustomerType VARCHAR(40) NOT NULL</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">CustomerType</text>
      <text x="218" y="244" class="type">VARCHAR(40)</text></g><g><title>IsActive BOOLEAN NOT NULL</title>
      <rect x="1" y="252" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="268" class="key"></text>
      <text x="52" y="268" class="column">IsActive</text>
      <text x="218" y="268" class="type">BOOLEAN</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      
      <text x="11" y="292" class="key"></text>
      <text x="52" y="292" class="column">IsDeleted</text>
      <text x="218" y="292" class="type">BOOLEAN</text></g><g><title>CreatedAt TIMESTAMP NOT NULL</title>
      <rect x="1" y="300" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="316" class="key"></text>
      <text x="52" y="316" class="column">CreatedAt</text>
      <text x="218" y="316" class="type">TIMESTAMP</text></g></g><g class="entity" data-entity="Suppliers" transform="translate(964 1784)">
  <title>Suppliers</title>
  <rect x="0" y="0" width="324" height="240" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Suppliers</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>Name VARCHAR(200) NOT NULL</title>
      
      <text x="11" y="100" class="key"></text>
      <text x="52" y="100" class="column">Name</text>
      <text x="218" y="100" class="type">VARCHAR(200)</text></g><g><title>Email VARCHAR(256) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">Email</text>
      <text x="218" y="124" class="type">VARCHAR(256)</text></g><g><title>Phone VARCHAR(50) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Phone</text>
      <text x="218" y="148" class="type">VARCHAR(50)</text></g><g><title>Address VARCHAR(500) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">Address</text>
      <text x="218" y="172" class="type">VARCHAR(500)</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">IsDeleted</text>
      <text x="218" y="196" class="type">BOOLEAN</text></g><g><title>CreatedAt TIMESTAMP NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">CreatedAt</text>
      <text x="218" y="220" class="type">TIMESTAMP</text></g></g><g class="entity" data-entity="Orders" transform="translate(495 990)">
  <title>Orders</title>
  <rect x="0" y="0" width="324" height="384" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Orders</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>CustomerId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">CustomerId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>OrderNumber VARCHAR(50) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">OrderNumber</text>
      <text x="218" y="124" class="type">VARCHAR(50)</text></g><g><title>OrderDate TIMESTAMP NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">OrderDate</text>
      <text x="218" y="148" class="type">TIMESTAMP</text></g><g><title>Status VARCHAR(50) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">Status</text>
      <text x="218" y="172" class="type">VARCHAR(50)</text></g><g><title>TotalAmount NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">TotalAmount</text>
      <text x="218" y="196" class="type">NUMERIC(18,2)</text></g><g><title>Discount NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">Discount</text>
      <text x="218" y="220" class="type">NUMERIC(18,2)</text></g><g><title>Tax NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">Tax</text>
      <text x="218" y="244" class="type">NUMERIC(18,2)</text></g><g><title>GrandTotal NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="252" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="268" class="key"></text>
      <text x="52" y="268" class="column">GrandTotal</text>
      <text x="218" y="268" class="type">NUMERIC(18,2)</text></g><g><title>PaymentStatus VARCHAR(40) NOT NULL</title>
      
      <text x="11" y="292" class="key"></text>
      <text x="52" y="292" class="column">PaymentStatus</text>
      <text x="218" y="292" class="type">VARCHAR(40)</text></g><g><title>RowVersion BYTEA</title>
      <rect x="1" y="300" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="316" class="key"></text>
      <text x="52" y="316" class="column">RowVersion</text>
      <text x="218" y="316" class="type">BYTEA</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      
      <text x="11" y="340" class="key"></text>
      <text x="52" y="340" class="column">IsDeleted</text>
      <text x="218" y="340" class="type">BOOLEAN</text></g><g><title>CreatedAt TIMESTAMP NOT NULL</title>
      <rect x="1" y="348" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="364" class="key"></text>
      <text x="52" y="364" class="column">CreatedAt</text>
      <text x="218" y="364" class="type">TIMESTAMP</text></g></g><g class="entity" data-entity="OrderItems" transform="translate(26 2140.8)">
  <title>OrderItems</title>
  <rect x="0" y="0" width="324" height="264" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">OrderItems</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>OrderId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">OrderId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>ProductId UUID NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key">FK</text>
      <text x="52" y="124" class="column">ProductId</text>
      <text x="218" y="124" class="type">UUID</text></g><g><title>Quantity NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Quantity</text>
      <text x="218" y="148" class="type">NUMERIC(18,2)</text></g><g><title>UnitPrice NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">UnitPrice</text>
      <text x="218" y="172" class="type">NUMERIC(18,2)</text></g><g><title>UnitCost NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">UnitCost</text>
      <text x="218" y="196" class="type">NUMERIC(18,2)</text></g><g><title>Total NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">Total</text>
      <text x="218" y="220" class="type">NUMERIC(18,2)</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">IsDeleted</text>
      <text x="218" y="244" class="type">BOOLEAN</text></g></g><g class="entity" data-entity="Purchases" transform="translate(495 1857.3)">
  <title>Purchases</title>
  <rect x="0" y="0" width="324" height="264" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Purchases</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>SupplierId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">SupplierId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>PurchaseDate TIMESTAMP NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">PurchaseDate</text>
      <text x="218" y="124" class="type">TIMESTAMP</text></g><g><title>TotalAmount NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">TotalAmount</text>
      <text x="218" y="148" class="type">NUMERIC(18,2)</text></g><g><title>Status VARCHAR(50) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">Status</text>
      <text x="218" y="172" class="type">VARCHAR(50)</text></g><g><title>ReferenceNumber VARCHAR(100)</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">ReferenceNumber</text>
      <text x="218" y="196" class="type">VARCHAR(100)</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">IsDeleted</text>
      <text x="218" y="220" class="type">BOOLEAN</text></g><g><title>CreatedAt TIMESTAMP NOT NULL</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">CreatedAt</text>
      <text x="218" y="244" class="type">TIMESTAMP</text></g></g><g class="entity" data-entity="PurchaseItems" transform="translate(26 1860.8)">
  <title>PurchaseItems</title>
  <rect x="0" y="0" width="324" height="240" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">PurchaseItems</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>PurchaseId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">PurchaseId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>ProductId UUID NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key">FK</text>
      <text x="52" y="124" class="column">ProductId</text>
      <text x="218" y="124" class="type">UUID</text></g><g><title>Quantity NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Quantity</text>
      <text x="218" y="148" class="type">NUMERIC(18,2)</text></g><g><title>UnitPrice NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">UnitPrice</text>
      <text x="218" y="172" class="type">NUMERIC(18,2)</text></g><g><title>Total NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">Total</text>
      <text x="218" y="196" class="type">NUMERIC(18,2)</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">IsDeleted</text>
      <text x="218" y="220" class="type">BOOLEAN</text></g></g><g class="entity" data-entity="Inventories" transform="translate(26 1201)">
  <title>Inventories</title>
  <rect x="0" y="0" width="324" height="288" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Inventories</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>ProductId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">ProductId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>CurrentStock NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">CurrentStock</text>
      <text x="218" y="124" class="type">NUMERIC(18,2)</text></g><g><title>MinimumStockLevel NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">MinimumStockLevel</text>
      <text x="218" y="148" class="type">NUMERIC(18,2)</text></g><g><title>MaximumStockLevel NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">MaximumStockLevel</text>
      <text x="218" y="172" class="type">NUMERIC(18,2)</text></g><g><title>ReorderLevel NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">ReorderLevel</text>
      <text x="218" y="196" class="type">NUMERIC(18,2)</text></g><g><title>LastUpdated TIMESTAMP NOT NULL</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">LastUpdated</text>
      <text x="218" y="220" class="type">TIMESTAMP</text></g><g><title>RowVersion BYTEA</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">RowVersion</text>
      <text x="218" y="244" class="type">BYTEA</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      <rect x="1" y="252" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="268" class="key"></text>
      <text x="52" y="268" class="column">IsDeleted</text>
      <text x="218" y="268" class="type">BOOLEAN</text></g></g><g class="entity" data-entity="StockTransactions" transform="translate(26 790.3)">
  <title>StockTransactions</title>
  <rect x="0" y="0" width="324" height="312" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">StockTransactions</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>ProductId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">ProductId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>TransactionType VARCHAR(50) NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key"></text>
      <text x="52" y="124" class="column">TransactionType</text>
      <text x="218" y="124" class="type">VARCHAR(50)</text></g><g><title>Quantity NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Quantity</text>
      <text x="218" y="148" class="type">NUMERIC(18,2)</text></g><g><title>PreviousStock NUMERIC(18,2) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">PreviousStock</text>
      <text x="218" y="172" class="type">NUMERIC(18,2)</text></g><g><title>NewStock NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">NewStock</text>
      <text x="218" y="196" class="type">NUMERIC(18,2)</text></g><g><title>ReferenceNumber VARCHAR(100)</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">ReferenceNumber</text>
      <text x="218" y="220" class="type">VARCHAR(100)</text></g><g><title>ReferenceId UUID</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">ReferenceId</text>
      <text x="218" y="244" class="type">UUID</text></g><g><title>UserId VARCHAR(450)</title>
      <rect x="1" y="252" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="268" class="key"></text>
      <text x="52" y="268" class="column">UserId</text>
      <text x="218" y="268" class="type">VARCHAR(450)</text></g><g><title>CreatedAt TIMESTAMP NOT NULL</title>
      
      <text x="11" y="292" class="key"></text>
      <text x="52" y="292" class="column">CreatedAt</text>
      <text x="218" y="292" class="type">TIMESTAMP</text></g></g><g class="entity" data-entity="Payments" transform="translate(26 318.8)">
  <title>Payments</title>
  <rect x="0" y="0" width="324" height="408" rx="10" fill="#fffefc" stroke="#b79c89"/>
  <path d="M10 0H314Q324 0 324 10V36H0V10Q0 0 10 0Z" fill="#634437"/>
  <text x="13" y="23" class="table-name">Payments</text><g><title>Id UUID NOT NULL</title>
      
      <text x="11" y="52" class="key">PK</text>
      <text x="52" y="52" class="column">Id</text>
      <text x="218" y="52" class="type">UUID</text></g><g><title>TenantId UUID NOT NULL</title>
      <rect x="1" y="60" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="76" class="key">FK</text>
      <text x="52" y="76" class="column">TenantId</text>
      <text x="218" y="76" class="type">UUID</text></g><g><title>OrderId UUID NOT NULL</title>
      
      <text x="11" y="100" class="key">FK</text>
      <text x="52" y="100" class="column">OrderId</text>
      <text x="218" y="100" class="type">UUID</text></g><g><title>CustomerId UUID NOT NULL</title>
      <rect x="1" y="108" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="124" class="key">FK</text>
      <text x="52" y="124" class="column">CustomerId</text>
      <text x="218" y="124" class="type">UUID</text></g><g><title>Amount NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="148" class="key"></text>
      <text x="52" y="148" class="column">Amount</text>
      <text x="218" y="148" class="type">NUMERIC(18,2)</text></g><g><title>PaymentMethod VARCHAR(50) NOT NULL</title>
      <rect x="1" y="156" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="172" class="key"></text>
      <text x="52" y="172" class="column">PaymentMethod</text>
      <text x="218" y="172" class="type">VARCHAR(50)</text></g><g><title>PaymentDate TIMESTAMP NOT NULL</title>
      
      <text x="11" y="196" class="key"></text>
      <text x="52" y="196" class="column">PaymentDate</text>
      <text x="218" y="196" class="type">TIMESTAMP</text></g><g><title>ReferenceNo VARCHAR(100)</title>
      <rect x="1" y="204" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="220" class="key"></text>
      <text x="52" y="220" class="column">ReferenceNo</text>
      <text x="218" y="220" class="type">VARCHAR(100)</text></g><g><title>Status VARCHAR(30) NOT NULL</title>
      
      <text x="11" y="244" class="key"></text>
      <text x="52" y="244" class="column">Status</text>
      <text x="218" y="244" class="type">VARCHAR(30)</text></g><g><title>Currency VARCHAR(10) NOT NULL</title>
      <rect x="1" y="252" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="268" class="key"></text>
      <text x="52" y="268" class="column">Currency</text>
      <text x="218" y="268" class="type">VARCHAR(10)</text></g><g><title>RefundedAmount NUMERIC(18,2) NOT NULL</title>
      
      <text x="11" y="292" class="key"></text>
      <text x="52" y="292" class="column">RefundedAmount</text>
      <text x="218" y="292" class="type">NUMERIC(18,2)</text></g><g><title>ProviderReference VARCHAR(200)</title>
      <rect x="1" y="300" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="316" class="key"></text>
      <text x="52" y="316" class="column">ProviderReference</text>
      <text x="218" y="316" class="type">VARCHAR(200)</text></g><g><title>RowVersion BYTEA</title>
      
      <text x="11" y="340" class="key"></text>
      <text x="52" y="340" class="column">RowVersion</text>
      <text x="218" y="340" class="type">BYTEA</text></g><g><title>IsDeleted BOOLEAN NOT NULL</title>
      <rect x="1" y="348" width="322" height="24" fill="#f5f0eb"/>
      <text x="11" y="364" class="key"></text>
      <text x="52" y="364" class="column">IsDeleted</text>
      <text x="218" y="364" class="type">BOOLEAN</text></g><g><title>CreatedAt TIMESTAMP NOT NULL</title>
      
      <text x="11" y="388" class="key"></text>
      <text x="52" y="388" class="column">CreatedAt</text>
      <text x="218" y="388" class="type">TIMESTAMP</text></g></g></svg>siness Operating System

**One platform to manage your business. One intelligent assistant to help you run it.**

BusinessOS is an AI-powered, multi-tenant business management platform designed to help freelancers, startups, agencies, and growing businesses manage their operations from a unified workspace.

From customer relationships and inventory to sales, procurement, invoicing, and financial analytics, BusinessOS brings essential business operations together. Its AI-powered assistant combines tool execution and Retrieval-Augmented Generation (RAG) to help users interact with business information more naturally.

Built with **ASP.NET Core, .NET 10, Angular 19, Microsoft SQL Server, Qdrant, and OpenAI**, BusinessOS explores how modern enterprise architecture and AI agent capabilities can work together in a practical business application. The solution is maintained in two repositories: this repository contains the backend/API and supporting services, while the separate Angular repository contains the web frontend.

---

<!--
PROJECT VISUALS:
Add real screenshots to docs/assets/ before publishing.
Recommended: dashboard, inventory, sales, and AI assistant.
-->
<img width="1920" height="1080" alt="business_os" src="https://github.com/user-attachments/assets/69688b96-800c-484c-80c1-55c673dadea3" />
<!-- <p align="center">
  <img src="docs/assets/businessos-dashboard.png" alt="BusinessOS Dashboard" width="100%">
</p> -->

<p align="center">
  <strong>Manage operations. Understand your data. Work smarter with AI.</strong>
</p>

<p align="center">
  <a href="#-key-features">Features</a> •
  <a href="#-architecture">Architecture</a> •
  <a href="#-technology-stack">Tech Stack</a> •
  <a href="#-getting-started">Getting Started</a> •
  <a href="#-documentation">Documentation</a> •
  <a href="CONTRIBUTING.md">Contributing</a>
</p>

---

## The Problem We're Solving

Growing businesses often manage inventory, customers, sales, finances, and daily operations across disconnected tools and spreadsheets.

This creates fragmented information, manual work, limited visibility, and difficulty making informed decisions.

**BusinessOS brings these operations into one platform, with an AI assistant that makes business information easier to access and interact with.**

## Key Features

### Business Management

- **Inventory Management** — Organize products, monitor stock, and manage inventory operations.
- **Customer Relationship Management** — Maintain customer information and business relationships.
- **Sales & Order Management** — Manage sales transactions and order workflows.
- **Procurement** — Support purchasing and supplier-related operations.
- **Invoicing & Finance** — Manage invoicing and access financial information.
- **Business Analytics** — Understand business activity through analytics and reporting.

### AI-Powered Business Assistant

BusinessOS integrates an AI assistant designed to interact with business information and support natural-language workflows.

- **AI Tool Execution** — Connect natural-language requests with application capabilities.
- **Retrieval-Augmented Generation (RAG)** — Retrieve relevant business knowledge using vector search.
- **Semantic Search** — Find relevant information based on meaning rather than exact keyword matches.
- **Context-Aware Responses** — Ground responses in available business context.
- **Voice Interaction** — Support voice-based interaction through speech synthesis.

### Enterprise-Oriented Engineering

- Multi-tenant application architecture.
- Authentication with ASP.NET Core Identity and JWT.
- Role-Based Access Control (RBAC) and permission policies.
- Clean Architecture and separation of concerns.
- CQRS-based application workflows.
- Structured logging and centralized error handling.
- Containerized infrastructure with Docker.

---

## AI Architecture

The interesting part of BusinessOS is not simply connecting an LLM to a chat interface.

The goal is to connect AI capabilities with actual application functionality while maintaining application-level authorization and business context.

The AI integration combines:

| Component | Responsibility |
|---|---|
| OpenAI | Language generation and embeddings |
| AI Agent | Interprets requests and coordinates tools |
| RAG Pipeline | Retrieves relevant contextual information |
| Qdrant | Stores and searches vector embeddings |
| Business APIs | Provide application functionality |
| Tenant Context | Supports tenant-scoped business operations |

**Design principle:** AI-generated responses should not replace business logic or server-side authorization. Application permissions and business rules remain the responsibility of the backend.

---

## Architecture

BusinessOS follows Clean Architecture and Domain-Driven Design principles to separate business logic, application workflows, infrastructure, and API delivery.

### High-Level System Architecture

The active EF Core DbContext and SQL Server provider registration live in BusinessOS.Infrastructure. The solution contains a BusinessOS.Persistence project, but the API currently references Infrastructure for its runtime persistence path.

```mermaid
graph TD
    Client[Web & Mobile Clients]

    Client --> API[BusinessOS API]

    subgraph Backend["BusinessOS Backend"]
        API --> Middleware[Middleware Pipeline]
        Middleware --> Endpoints[Minimal API Endpoints]
        Endpoints --> CQRS[MediatR CQRS Pipeline]

        CQRS --> App[Application Layer]
        App --> Domain[Domain Layer]

        App --> Infra[Infrastructure Layer]
        Infra --> Agent[AI Agent & Planner]
        Infra --> RAG[RAG & Retrieval Pipeline]
        Infra --> Sync[Vector Synchronization]

        Infra --> DB[(Microsoft SQL Server)]
        Sync --> VectorDB[(Qdrant)]
    end

    Agent --> OpenAI[OpenAI API]
    RAG --> VectorDB
    Agent --> App
```

### Architectural Principles

- Separation of concerns through independent application layers.
- Dependency inversion and dependency injection.
- Domain-focused business logic.
- CQRS for separating application commands and queries.
- Middleware-based request processing.
- Centralized exception handling and structured logging.
- Integration boundaries for external AI and infrastructure services.

---

## Technology Stack

| Category | Technologies |
|---|---|
| Backend | ASP.NET Core, .NET 10 Web API |
| Frontend | Angular |
| Architecture | Clean Architecture, DDD, CQRS |
| Application Mediation | MediatR |
| Database | Microsoft SQL Server, Entity Framework Core 10 |
| Vector Database | Qdrant |
| AI & LLM | OpenAI API |
| Embeddings | text-embedding-3-small |
| AI Agent | LLM-based and heuristic tool routing |
| Authentication | ASP.NET Core Identity, JWT |
| Authorization | RBAC, Dynamic Permission Policies |
| Real-Time Communication | SignalR |
| Document Generation | QuestPDF |
| Logging | Serilog |
| Infrastructure | Docker, Docker Compose |

---

## Documentation

BusinessOS includes detailed technical documentation to help developers understand the architecture, implementation, and internal workflows.

| Area | Documentation |
|---|---|
| Documentation Overview | [Documentation Index](docs/README.md) |
| Product Overview | [Product Overview](docs/PRODUCT_OVERVIEW.md) |
| Verified Technology Stack | [Technology Stack](docs/TECHNOLOGY_STACK.md) |
| AI Employee Runtime | [Agent Workforce](docs/AGENT_WORKFORCE.md) |
| Developer Setup | [Developer Onboarding](docs/DEVELOPER_ONBOARDING.md) |
| Implementation Status | [Roadmap and Status](docs/ROADMAP_AND_STATUS.md) |
| Architecture | [Architecture & Layering](docs/Architecture.md) |
| Project Structure | [Folder Structure](docs/Folder-Structure.md) |
| Request Processing | [Request Lifecycle](docs/Request-Lifecycle.md) |
| Authentication | [Authentication](docs/Authentication.md) |
| Authorization | [Authorization & RBAC](docs/Authorization.md) |
| Dependency Injection | [Dependency Injection](docs/Dependency-Injection.md) |
| Middleware | [Middleware Pipeline](docs/Middleware.md) |
| CQRS | [CQRS & MediatR](docs/CQRS.md) |
| AI Agent | [AI Agent Architecture](docs/AI-Agent.md) |
| RAG | [Retrieval-Augmented Generation](docs/RAG.md) |
| Prompt Engineering | [Prompt Pipeline](docs/Prompt-Pipeline.md) |
| Vector Search | [Qdrant & Vector Search](docs/Vector-Search.md) |
| Database | [Database & Multi-Tenancy](docs/Database.md) |
| Entity Relationships | [ERD & Database Schema](docs/Entity-Relationships.md) |
| Services | [Application Services](docs/Services.md) |
| API Routes | [API Route Reference](docs/Controllers.md) |
| API Workflows | [API Flow Diagrams](docs/API-Flow.md) |
| Configuration | [Configuration Reference](docs/Configuration.md) |
| Logging | [Logging & Audit Trails](docs/Logging.md) |
| Error Handling | [Error Handling](docs/Error-Handling.md) |
| Deployment | [Docker & Deployment](docs/Deployment.md) |
| Business Workflows | [Domain Workflows](docs/Workflows.md) |

---

## Getting Started

The easiest way for a new contributor to run the complete application is the **Windows + Docker workflow**. It starts the API, Angular frontend, Qdrant, and an isolated Microsoft SQL Server development database. You do not need to install SQL Server or Node.js locally for this workflow.

### Prerequisites

- [Git for Windows](https://git-scm.com/downloads)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) running with its engine ready

### 1. Clone both repositories side by side

The backend Docker Compose configuration uses the sibling frontend folder as its build context. Keep both repositories under the same parent directory:

~~~powershell
mkdir C:\dev
cd C:\dev

git clone https://github.com/aliahsan9/BusinessOS.git
git clone https://github.com/aliahsan9/BusinessOS_UI.git

cd .\BusinessOS
~~~

If C:\dev already exists, simply change into it instead of creating it again.

### 2. Generate local configuration

~~~powershell
.\dev.ps1 setup
~~~

This creates gitignored local environment files and a localhost development certificate. It does not overwrite existing local configuration.

### 3. Start BusinessOS

~~~powershell
.\dev.ps1 start
~~~

On first start, the helper starts SQL Server and Qdrant, checks and applies pending EF Core migrations to the isolated **BusinessOS_DockerDev** database, and then starts the API and Angular containers.

### 4. Open the application

| Service | Local URL |
|---|---|
| Angular frontend | http://127.0.0.1:4200 |
| ASP.NET Core API | http://127.0.0.1:5162 |
| Scalar API reference | http://127.0.0.1:5162/scalar |
| Qdrant dashboard | http://127.0.0.1:6333/dashboard |

An OpenAI API key is optional for starting the core application. AI features that require paid OpenAI calls remain unavailable until a valid key is configured in the ignored deploy/env/.env.dev file.

### 5. Stop the environment

~~~powershell
.\dev.ps1 stop
~~~

This stops containers but preserves database and Qdrant volumes. Do not use docker compose down -v unless you intentionally want to delete local data.

**Resource note:** The optional SQL Server container image is large. The startup script requires at least 8 GB free on the C: drive before pulling it. Allow Docker Desktop enough memory and disk space.

### Alternative: run services directly on Windows

For IDE debugging and hot reload, contributors can use Workflow A. It requires Node.js/npm and a local SQL Server Express instance; Docker runs Qdrant only. See [deploy/README.md](deploy/README.md) for exact commands and database safety notes.

For the full walkthrough, troubleshooting, architecture reading order, testing instructions, and contribution workflow, read:

- [Developer Onboarding](docs/DEVELOPER_ONBOARDING.md)
- [Contributing Guide](CONTRIBUTING.md)
- [Deployment and local environment guide](deploy/README.md)

---

## Configuration Reference

| Variable | Purpose |
|---|---|
| `ConnectionStrings__DefaultConnection` | Microsoft SQL Server connection string |
| `Jwt__Key` | JWT signing secret |
| `Ai__OpenAiApiKey` | OpenAI API credential |
| `Qdrant__Host` | Qdrant server hostname |
| `Qdrant__Port` | Qdrant gRPC port |

Keep environment-specific configuration outside source control.

---

## Project Goals & Future Direction

BusinessOS is an evolving project focused on bringing business software and practical AI capabilities together. See [Roadmap and Implementation Status](docs/ROADMAP_AND_STATUS.md) for a clear distinction between capabilities present in the current code and planned work.

Areas of continued development include:

- Improving AI agent reliability and tool-selection accuracy.
- Strengthening tenant isolation and authorization.
- Improving RAG retrieval quality and grounded responses.
- Expanding business analytics and operational insights.
- Improving automated testing, observability, and deployment.
- Enhancing the overall user experience.

---

## About the Developer

BusinessOS is developed by **Ali Ahsan**, a Computer Science student and software developer interested in building scalable backend systems, full-stack applications, and practical AI-powered products.

The project reflects hands-on exploration of:

- Enterprise application architecture with ASP.NET Core.
- Multi-tenant SaaS system design.
- AI agents and tool orchestration.
- Retrieval-Augmented Generation and vector databases.
- Secure API development and backend engineering.

**Interested in collaborating, contributing, or discussing opportunities around BusinessOS and AI-powered software engineering?**

Feel free to connect.

- GitHub: [@aliahsan9](https://github.com/aliahsan9)
- LinkedIn: [Ali Ahsan](https://www.linkedin.com/in/ali-ahsan-6895a9315/)

---

## License

See the repository's [LICENSE.txt](LICENSE.txt) for licensing information.


---

## Frontend Repository

BusinessOS uses a separate Angular application for its web interface. The frontend repository contains the user-facing workspace, public pages, authentication flows, business modules, Navla assistant UI, shared components, and frontend tests.

- **Frontend:** [BusinessOS_UI — Angular Web Application](https://github.com/aliahsan9/BusinessOS_UI)
- **Backend/API:** [BusinessOS — ASP.NET Core Backend](https://github.com/aliahsan9/BusinessOS)

The two repositories are designed to work together: the Angular application communicates with the BusinessOS API for authenticated business operations, tenant-scoped data, and real-time notifications. For a contributor setup walkthrough, see [Developer Onboarding](docs/DEVELOPER_ONBOARDING.md).

To explore, run, or contribute to the frontend, visit the **BusinessOS_UI** repository:

**https://github.com/aliahsan9/BusinessOS_UI**
