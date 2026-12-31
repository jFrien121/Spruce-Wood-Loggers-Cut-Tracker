CREATE OR REPLACE FUNCTION Cut_Tracker_Number_Of_Lifts_Get()
RETURNS TABLE (
    thickness double precision,
    width double precision,
	length double precision,
    numberOfLifts integer
)
LANGUAGE sql
AS $$
SELECT thickness
	  ,width
	  ,length
	  ,COUNT(*)::integer
FROM "Bundles"
WHERE "timeProcessed" > CURRENT_DATE::timestamp
GROUP BY thickness, width, length
ORDER BY length, thickness, width
$$;

CREATE OR REPLACE FUNCTION Cut_Tracker_Daily_Total_FBM_Get()
RETURNS double precision
LANGUAGE sql
AS $$
SELECT SUM((length * thickness * width * "numPieces")/12.0) 
FROM "Bundles"
WHERE "timeProcessed" > CURRENT_DATE::timestamp
$$;

CREATE OR REPLACE FUNCTION public.cut_tracker_standard_num_pieces_get(
	thicknessParam double precision, widthParam double precision)
    RETURNS TABLE(standardNumPieces integer) 
    LANGUAGE 'sql'

AS $$
SELECT "numPieces"
FROM "StandardNumPieces" AS s
WHERE EXISTS ( SELECT id FROM "StandardSizeRelationships" AS sr
				WHERE sr."StandardNumPiecesId" = s.id
					AND EXISTS (SELECT id 
									FROM "CutSizes" AS c
									WHERE c.thickness = thicknessParam 
										AND c.width = widthParam
										AND c.id = sr."CutSizeId"))
$$;
