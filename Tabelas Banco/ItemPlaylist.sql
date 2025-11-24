-- Table: public.ItemPlaylist

-- DROP TABLE IF EXISTS public."ItemPlaylist";

CREATE TABLE IF NOT EXISTS public."ItemPlaylist"
(
    "PlaylistID" integer NOT NULL,
    "ConteudoID" integer NOT NULL,
    CONSTRAINT "PK_ItemPlaylist" PRIMARY KEY ("PlaylistID", "ConteudoID")
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS public."ItemPlaylist"
    OWNER to postgres;