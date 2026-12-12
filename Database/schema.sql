
BEGIN;

CREATE TABLE "Series"
(
    "Id" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL UNIQUE,
    "Category" VARCHAR(50) NOT NULL,
    "Description" TEXT NOT NULL
);

CREATE TABLE "Elements"
(
    "Id" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Name" VARCHAR(50) NOT NULL UNIQUE,
    "Symbol" VARCHAR(20) NOT NULL,
    "ColorHex" VARCHAR(7) NOT NULL,

    CHECK ("ColorHex" ~ '^#[0-9A-Fa-f]{6}$')
);

CREATE TABLE "Talents"
(
    "Id" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL UNIQUE,
    "IsPassive" BOOLEAN NOT NULL,
    "IconUrl" TEXT
);

CREATE TABLE "Cards"
(
    "Id" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "OriginalId" INTEGER NOT NULL UNIQUE,
    "Name" VARCHAR(200) NOT NULL,
    "SeriesId" INTEGER NOT NULL REFERENCES "Series" ("Id"),
    "ElementId" INTEGER NOT NULL REFERENCES "Elements" ("Id"),
    "TalentId" INTEGER NOT NULL REFERENCES "Talents" ("Id"),
    "ImageUrl" TEXT NOT NULL,
    "Hp" INTEGER NOT NULL,
    "Atk" INTEGER NOT NULL,
    "Def" INTEGER NOT NULL,
    "Spd" INTEGER NOT NULL,
    "TalentDescription" TEXT NOT NULL,
    "Quote" TEXT,
    "Artist" VARCHAR(200),
    "IsLatestPatch" BOOLEAN NOT NULL DEFAULT FALSE,

    CHECK ("OriginalId" > 0),
    CHECK ("Hp" > 0),
    CHECK ("Atk" > 0),
    CHECK ("Def" > 0),
    CHECK ("Spd" > 0)
);

CREATE INDEX "IX_Cards_SeriesId" ON "Cards" ("SeriesId");
CREATE INDEX "IX_Cards_ElementId" ON "Cards" ("ElementId");
CREATE INDEX "IX_Cards_TalentId" ON "Cards" ("TalentId");

COMMIT;
