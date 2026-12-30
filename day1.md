# FleetGo – MongoDB Practical Assignment

## Section A – Database creation and insertion (15 marks)

### 1. Connect to the MongoDB server using mongosh. Display existing databases, select fleetgo_rental, create vehicles, and display the collections. Refresh the Compass database list.
```code
show dbs
use fleetgo_rental
db.createCollection("vehicles")
show collections
```

### 2. Insert V101 using a single-document operation. Include its embedded branch and specifications, string array, pickupSlots array, insuranceIncluded and createdAt.
```code
db.vehicles.insertOne({
  vehicleId: "V101",
  name: "Swift",
  category: "Hatchback",
  dailyRate: 1400,
  availableUnits: 6,
  active: true,
  branch: { code: "CHN-01", city: "Chennai" },
  specifications: { seats: 5, fuel: "Petrol", transmission: "Manual" },
  tags: ["budget", "city"],
  pickupSlots: [
    { shift: "Morning", units: 4 },
    { shift: "Evening", units: 2 }
  ],
  insuranceIncluded: true,
  createdAt: ISODate("2026-12-01T00:00:00Z")
})
```

### 3. Insert V102 through V110 using one multi-document operation. Use the values from both input tables, including deliberately missing optional fields. Do not create duplicate vehicle IDs.
```code
db.vehicles.insertMany([
  {
    vehicleId: "V102",
    name: "Baleno",
    category: "Hatchback",
    dailyRate: 1600,
    availableUnits: 4,
    active: true,
    branch: { code: "CBE-01", city: "Coimbatore" },
    specifications: { seats: 5, fuel: "Petrol", transmission: "Automatic" },
    tags: ["budget", "city"],
    pickupSlots: [
      { shift: "Morning", units: 0 },
      { shift: "Evening", units: 4 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V103",
    name: "City",
    category: "Sedan",
    dailyRate: 2200,
    availableUnits: 3,
    active: true,
    branch: { code: "CHN-01", city: "Chennai" },
    specifications: { seats: 5, fuel: "Petrol", transmission: "Manual" },
    tags: ["business", "city"],
    pickupSlots: [
      { shift: "Morning", units: 2 },
      { shift: "Evening", units: 1 }
    ],
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V104",
    name: "Verna",
    category: "Sedan",
    dailyRate: 2400,
    availableUnits: 0,
    active: false,
    branch: { code: "BLR-01", city: "Bengaluru" },
    specifications: { seats: 5, fuel: "Petrol", transmission: "Automatic" },
    tags: ["business", "premium"],
    pickupSlots: [
      { shift: "Morning", units: 0 },
      { shift: "Evening", units: 0 }
    ],
    insuranceIncluded: false,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V105",
    name: "Creta",
    category: "SUV",
    dailyRate: 2800,
    availableUnits: 5,
    active: true,
    branch: { code: "CBE-01", city: "Coimbatore" },
    specifications: { seats: 5, fuel: "Diesel", transmission: "Automatic" },
    tags: ["family", "premium"],
    pickupSlots: [
      { shift: "Morning", units: 3 },
      { shift: "Evening", units: 2 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V106",
    name: "Seltos",
    category: "SUV",
    dailyRate: 2800,
    availableUnits: 2,
    active: true,
    branch: { code: "CHN-01", city: "Chennai" },
    specifications: { seats: 5, fuel: "Diesel", transmission: "Manual" },
    tags: ["family", "business"],
    pickupSlots: [
      { shift: "Morning", units: 0 },
      { shift: "Evening", units: 2 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V107",
    name: "Innova",
    category: "Van",
    dailyRate: 3800,
    availableUnits: 4,
    active: true,
    branch: { code: "BLR-01", city: "Bengaluru" },
    specifications: { seats: 7, fuel: "Diesel", transmission: "Automatic" },
    tags: ["family", "airport"],
    pickupSlots: [
      { shift: "Morning", units: 2 },
      { shift: "Evening", units: 2 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V108",
    name: "Ertiga",
    category: "Van",
    dailyRate: 2600,
    availableUnits: 1,
    active: true,
    branch: { code: "CBE-01", city: "Coimbatore" },
    specifications: { seats: 7, fuel: "Petrol", transmission: "Manual" },
    tags: ["family", "budget"],
    pickupSlots: [
      { shift: "Morning", units: 1 },
      { shift: "Evening", units: 0 }
    ],
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V109",
    name: "Nexon EV",
    category: "SUV",
    dailyRate: 3000,
    availableUnits: 3,
    active: true,
    branch: { code: "BLR-01", city: "Bengaluru" },
    specifications: { seats: 5, fuel: "Electric", transmission: "Automatic" },
    tags: ["eco", "premium"],
    pickupSlots: [
      { shift: "Morning", units: 2 },
      { shift: "Evening", units: 1 }
    ],
    insuranceIncluded: true,
    createdAt: ISODate("2026-12-01T00:00:00Z")
  },
  {
    vehicleId: "V110",
    name: "Tiago EV",
    category: "Hatchback",
    dailyRate: 1800,
    availableUnits: 0,
    active: false,
    branch: { code: "CHN-01", city: "Chennai" },
    specifications: { seats: 5, fuel: "Electric", transmission: "Automatic" },
    tags: ["eco", "budget"],
    pickupSlots: [
      { shift: "Morning", units: 0 },
      { shift: "Evening", units: 0 }
    ],
    createdAt: ISODate("2026-12-01T00:00:00Z")
  }
])
```

### 4. Display all documents and their total count. Retrieve V105 alone and verify its nested fields in Compass. Show that the same data is visible in both clients.
```code
db.vehicles.find()
db.vehicles.countDocuments() // Expected: 10
db.vehicles.findOne({ vehicleId: "V105" })
```
![alt text](screenshots/11.png)

## Section B – CRUD read operations and filters (20 marks)

### 5. Find all vehicles in the SUV category using an equality comparison. Then find all vehicles not in that category.
```code
db.vehicles.find({ category: { $eq: "SUV" } })
db.vehicles.find({ category: { $ne: "SUV" } })
```

### 6. Find vehicles with a daily rate greater than ₹2,400. Separately, find vehicles with a daily rate greater than or equal to ₹2,800.
```code
db.vehicles.find({ dailyRate: { $gt: 2400 } })
db.vehicles.find({ dailyRate: { $gte: 2800 } })
```

### 7. Find vehicles with fewer than three available units. Separately, find vehicles with at most one unit available.
```code
db.vehicles.find({ availableUnits: { $lt: 3 } })
db.vehicles.find({ availableUnits: { $lte: 1 } })
```

### 8. Show vehicles whose daily rate is between ₹1,600 and ₹2,800 inclusive.
```code
db.vehicles.find({ dailyRate: { $gte: 1600, $lte: 2800 } })
```

### 9. Find vehicles in Hatchback or Sedan categories using a list-membership operator. Then retrieve vehicles outside both categories using the opposite operator.
```code
db.vehicles.find({ category: { $in: ["Hatchback", "Sedan"] } })
db.vehicles.find({ category: { $nin: ["Hatchback", "Sedan"] } })
```

### 10. Retrieve active vehicles whose daily rate does not exceed ₹2,800 and that have at least two available units. Use an explicit logical AND.
```code
db.vehicles.find({
  $and: [
    { active: true },
    { dailyRate: { $lte: 2800 } },
    { availableUnits: { $gte: 2 } }
  ]
})
```

### 11. Retrieve vehicles that are either inactive or have a daily rate below ₹1,500. Use a logical OR.
```code
db.vehicles.find({
  $or: [
    { active: false },
    { dailyRate: { $lt: 1500 } }
  ]
})
```

### 12. Find vehicles whose name starts with "s", ignoring case. Then find names ending in "EV".
```code
db.vehicles.find({ name: { $regex: /^s/i } })
db.vehicles.find({ name: { $regex: /EV$/ } })
```

### 13. Identify the records where insuranceIncluded exists, and those where it is absent. Confirm that an explicit false is not the same as a missing field.
```code
db.vehicles.find({ insuranceIncluded: { $exists: true } })
db.vehicles.find({ insuranceIncluded: { $exists: false } })
```

## Section C – Embedding and arrays (20 marks)

### 14. Find vehicles offered by the Chennai branch using the embedded city field. Return the vehicle ID, name and branch only.
```code
db.vehicles.find(
  { "branch.city": "Chennai" },
  { _id: 0, vehicleId: 1, name: 1, branch: 1 }
)
```

### 15. Find vehicles with at least seven seats and Automatic transmission. Use nested-field conditions.
```code
db.vehicles.find({
  "specifications.seats": { $gte: 7 },
  "specifications.transmission": "Automatic"
})
```

### 16. Find vehicles with Electric fuel and at least one available unit. Sort by daily rate ascending.
```code
db.vehicles.find({
  "specifications.fuel": "Electric",
  availableUnits: { $gte: 1 }
}).sort({ dailyRate: 1 })
```

### 17. Find vehicles tagged "family". Then retrieve vehicles containing both "family" and "premium" tags.
```code
db.vehicles.find({ tags: "family" })
db.vehicles.find({ tags: { $all: ["family", "premium"] } })
```

### 18. Retrieve vehicles that contain at least one of the tags "eco", "budget" or "airport".
```code
db.vehicles.find({ tags: { $in: ["eco", "budget", "airport"] } })
```

### 19. Find all vehicles that have a Morning pickup slot with at least one unit available. Ensure both conditions belong to the same embedded array element.
```code
db.vehicles.find({
  pickupSlots: { $elemMatch: { shift: "Morning", units: { $gte: 1 } } }
})
```

### 20. Find vehicles with an Evening pickup slot having at least two units. Explain briefly why V102 does not qualify for question 19 although its Evening slot has available units.
```code
db.vehicles.find({
  pickupSlots: { $elemMatch: { shift: "Evening", units: { $gte: 2 } } }
})
```

## Section D – Projection, sorting and pagination (20 marks)

### 21. Display only vehicleId, name and dailyRate for active vehicles. Exclude the automatically generated MongoDB _id.
```code
db.vehicles.find(
  { active: true },
  { _id: 0, vehicleId: 1, name: 1, dailyRate: 1 }
)
```

### 22. Retrieve all vehicle fields except tags and pickupSlots using an exclusion projection. Keep _id.
```code
db.vehicles.find({}, { tags: 0, pickupSlots: 0 })
```

### 23. Display the name, branch.city and specifications.seats of vehicles with at least three available units, hiding _id.
```code
db.vehicles.find(
  { availableUnits: { $gte: 3 } },
  { _id: 0, name: 1, "branch.city": 1, "specifications.seats": 1 }
)
```

### 24. Display all active vehicles in descending daily-rate order. Use vehicleId ascending as the tie-breaker when two rates are identical.
```code
db.vehicles.find({ active: true }).sort({ dailyRate: -1, vehicleId: 1 })
```

### 25. Retrieve the three cheapest currently rentable models (active and availableUnits greater than zero). Return only vehicleId, name, dailyRate and availableUnits, and use a deterministic order.
```code
db.vehicles.find(
  { active: true, availableUnits: { $gt: 0 } },
  { _id: 0, vehicleId: 1, name: 1, dailyRate: 1, availableUnits: 1 }
).sort({ dailyRate: 1, vehicleId: 1 }).limit(3)
```

### 26. Simulate the catalogue API with a page size of three. Retrieve page 1, then page 2, of active vehicles ordered by dailyRate ascending, with vehicleId ascending as a tie-breaker. Use skip and limit. Verify that the two pages do not overlap.
```code
// Page 1
db.vehicles.find({ active: true })
  .sort({ dailyRate: 1, vehicleId: 1 })
  .skip(0)
  .limit(3)

// Page 2
db.vehicles.find({ active: true })
  .sort({ dailyRate: 1, vehicleId: 1 })
  .skip(3)
  .limit(3)
```

## Section E – Update, replacement and upsert (15 marks)

### 27. Change V103 dailyRate to ₹2,350 without replacing the entire document. Change V105 specifications.transmission to "Manual" using a nested-field update.
```code
db.vehicles.find({ vehicleId: { $in: ["V103", "V105"] } })

db.vehicles.updateOne(
  { vehicleId: "V103" },
  { $set: { dailyRate: 2350 } }
)

db.vehicles.updateOne(
  { vehicleId: "V105" },
  { $set: { "specifications.transmission": "Manual" } }
)

db.vehicles.find({ vehicleId: { $in: ["V103", "V105"] } })
```

### 28. During a temporary branch outage, deactivate every vehicle in Coimbatore in one operation. Verify all matching vehicles are inactive, then reactivate the same branch records.
```code
db.vehicles.find({ "branch.city": "Coimbatore" }, { vehicleId: 1, active: 1 })

db.vehicles.updateMany(
  { "branch.city": "Coimbatore" },
  { $set: { active: false } }
)

db.vehicles.find({ "branch.city": "Coimbatore" }, { vehicleId: 1, active: 1 })

db.vehicles.updateMany(
  { "branch.city": "Coimbatore" },
  { $set: { active: true } }
)

db.vehicles.find({ "branch.city": "Coimbatore" }, { vehicleId: 1, active: 1 })
```

### 29. Increase V101 availableUnits by two when returned vehicles pass inspection. Then reduce that number by one only if the current count is at least one, using an increment/decrement operator and a conditional filter. Leave pickup slots unchanged for this exercise.
```code
db.vehicles.findOne({ vehicleId: "V101" })

db.vehicles.updateOne(
  { vehicleId: "V101" },
  { $inc: { availableUnits: 2 } }
)

db.vehicles.findOne({ vehicleId: "V101" })

db.vehicles.updateOne(
  { vehicleId: "V101", availableUnits: { $gte: 1 } },
  { $inc: { availableUnits: -1 } }
)

db.vehicles.findOne({ vehicleId: "V101" })
```

### 30. Append the "weekend" tag to V107. Remove the "budget" tag from V108. Remove only the insuranceIncluded field from V104; keep other fields unchanged.
```code
db.vehicles.find({ vehicleId: { $in: ["V107", "V108", "V104"] } })

db.vehicles.updateOne(
  { vehicleId: "V107" },
  { $addToSet: { tags: "weekend" } }
)

db.vehicles.updateOne(
  { vehicleId: "V108" },
  { $pull: { tags: "budget" } }
)

db.vehicles.updateOne(
  { vehicleId: "V104" },
  { $unset: { insuranceIncluded: "" } }
)

db.vehicles.find({ vehicleId: { $in: ["V107", "V108", "V104"] } })
```

### 31. Correct the entire V110 record using a replacement operation: keep V110 as vehicleId, use name "Tiago EV Plus", category Hatchback, rate ₹1,950, availableUnits 2, active true, branch CHN-01/Chennai, seats 5, Electric fuel, Automatic transmission, tags ["eco","city"], Morning units 1, Evening units 1, and the original createdAt. Omit insuranceIncluded. Preserve the existing _id.
```code
db.vehicles.findOne({ vehicleId: "V110" })

db.vehicles.replaceOne(
  { vehicleId: "V110" },
  {
    vehicleId: "V110",
    name: "Tiago EV Plus",
    category: "Hatchback",
    dailyRate: 1950,
    availableUnits: 2,
    active: true,
    branch: { code: "CHN-01", city: "Chennai" },
    specifications: { seats: 5, fuel: "Electric", transmission: "Automatic" },
    tags: ["eco", "city"],
    pickupSlots: [
      { shift: "Morning", units: 1 },
      { shift: "Evening", units: 1 }
    ],
    createdAt: ISODate("2026-12-01T00:00:00Z")
  }
)

db.vehicles.findOne({ vehicleId: "V110" })
```

### 32. Upsert a new record V111: name "Aura", category Sedan, dailyRate ₹1,900, availableUnits 2, active true, branch CBE-01/Coimbatore, seats 5, Petrol fuel, Manual transmission, tags ["budget","city"], Morning units 1, Evening units 1, insuranceIncluded true, createdAt as the current BSON Date on insertion. Run the same upsert again with dailyRate ₹2,000; verify that only one V111 record exists and its original createdAt is unchanged.
```code
db.vehicles.find({ vehicleId: "V111" })
db.vehicles.updateOne(
  { vehicleId: "V111" },
  {
    $set: {
      name: "Aura",
      category: "Sedan",
      dailyRate: 1900,
      availableUnits: 2,
      active: true,
      branch: { code: "CBE-01", city: "Coimbatore" },
      specifications: { seats: 5, fuel: "Petrol", transmission: "Manual" },
      tags: ["budget", "city"],
      pickupSlots: [
        { shift: "Morning", units: 1 },
        { shift: "Evening", units: 1 }
      ],
      insuranceIncluded: true
    },
    $setOnInsert: {
      vehicleId: "V111",
      createdAt: new Date()
    }
  },
  { upsert: true }
)

db.vehicles.find({ vehicleId: "V111" })

db.vehicles.updateOne(
  { vehicleId: "V111" },
  {
    $set: {
      name: "Aura",
      category: "Sedan",
      dailyRate: 2000,
      availableUnits: 2,
      active: true,
      branch: { code: "CBE-01", city: "Coimbatore" },
      specifications: { seats: 5, fuel: "Petrol", transmission: "Manual" },
      tags: ["budget", "city"],
      pickupSlots: [
        { shift: "Morning", units: 1 },
        { shift: "Evening", units: 1 }
      ],
      insuranceIncluded: true
    },
    $setOnInsert: {
      vehicleId: "V111",
      createdAt: new Date()
    }
  },
  { upsert: true }
)
db.vehicles.find({ vehicleId: "V111" })
db.vehicles.countDocuments({ vehicleId: "V111" }) 
```

## Section F – Deletion and evidence (10 marks)

### 33. Remove the discontinued V104 record using a single-document deletion after previewing the matching document. Verify that it no longer exists.
```code
db.vehicles.findOne({ vehicleId: "V104" })
db.vehicles.deleteOne({ vehicleId: "V104" })
db.vehicles.findOne({ vehicleId: "V104" })
```

### 34. The rental contracts for V102 and V106 have ended. Preview both matching records using a list-membership filter, then delete them in one multi-document operation. Verify neither record remains. Never delete all records using an empty filter.
```code
db.vehicles.find({ vehicleId: { $in: ["V102", "V106"] } })
db.vehicles.deleteMany({ vehicleId: { $in: ["V102", "V106"] } })
db.vehicles.find({ vehicleId: { $in: ["V102", "V106"] } })
```

### 35. Report the final document count. Verify the updated V101, V103, V105, V107, V108, V110 and V111, and confirm in Compass that the removed records are absent.
```code
db.vehicles.countDocuments()

db.vehicles.find({
  vehicleId: { $in: ["V101", "V103", "V105", "V107", "V108", "V110", "V111"] }
}).sort({ vehicleId: 1 })
```