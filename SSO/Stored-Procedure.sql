CREATE OR REPLACE FUNCTION aspnetroles_delete(p_id character varying(50))
RETURNS integer AS $$
DECLARE
	row_count integer;
BEGIN
	DELETE FROM "AspNetRoles"
	WHERE "Id" = p_id;
	GET DIAGNOSTICS row_count = ROW_COUNT;
	RETURN row_count;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION aspnetroles_getbyid(p_id character varying(256))
RETURNS TABLE (
	"Id" character varying(256),
	"RoleName" character varying(256),
	"IsDeleted" boolean
) AS $$
BEGIN
	RETURN QUERY
	SELECT "Id", "RoleName", "IsDeleted"
	FROM "AspNetRoles"
	WHERE "IsDeleted" = false AND "Id" = p_id;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION aspnetroles_getlist(p_start int, p_length int, p_keywords character varying(500), OUT p_count int)
RETURNS TABLE (
	"Id" character varying(256),
	"RoleName" character varying(256),
	"IsDeleted" boolean,
	"STT" integer
) AS $$
BEGIN
	CREATE TEMPORARY TABLE temp AS
	SELECT "Id", "RoleName", "IsDeleted", ROW_NUMBER() OVER (ORDER BY "RoleName") AS STT
	FROM "AspNetRoles"
	WHERE "IsDeleted" = false
	AND (COALESCE(p_keywords, '') = '' OR "RoleName" LIKE '%' || p_keywords || '%');

	IF p_length > 0 THEN
		RETURN QUERY
		SELECT * FROM temp
		ORDER BY "RoleName"
		OFFSET p_start ROWS FETCH NEXT p_length ROWS ONLY;
	ELSE
		RETURN QUERY
		SELECT * FROM temp
		ORDER BY "RoleName";
	END IF;

	SELECT COUNT("Id") INTO p_count FROM temp;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION aspnetroles_insert(p_id character varying(50), p_name character varying(255))
RETURNS integer AS $$
BEGIN
	INSERT INTO "AspNetRoles" ("Id", "Name", "NormalizedName")
	VALUES (p_id, p_name, UPPER(p_name));
	RETURN FOUND;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION aspnetroles_update(p_id character varying(50), p_name character varying(255))
RETURNS integer AS $$
BEGIN
	UPDATE "AspNetRoles" SET
		"Name" = p_name,
		"NormalizedName" = UPPER(p_name)
	WHERE "Id" = p_id;
	RETURN FOUND;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION aspnetuserclaims_insertupdatebylist(p_claims AspNetUserClaimsType[], p_userid character varying(50))
RETURNS integer AS $$
DECLARE
	inserted_count integer := 0;
	updated_count integer := 0;
BEGIN
	INSERT INTO "AspNetUserClaims" ("UserId", "ClaimType", "ClaimValue")
	SELECT p_userid, a.ClaimType, a.ClaimValue
	FROM unnest(p_claims) a
	WHERE a.ClaimType NOT IN (SELECT x.ClaimType FROM "AspNetUserClaims" x WHERE x.UserId = p_userid);
	
	GET DIAGNOSTICS inserted_count = ROW_COUNT;
	
	UPDATE "AspNetUserClaims" SET
		"ClaimValue" = a.ClaimValue
	FROM unnest(p_claims) a
	WHERE a.ClaimType = "AspNetUserClaims"."ClaimType" AND "AspNetUserClaims"."UserId" = p_userid;
	
	GET DIAGNOSTICS updated_count = ROW_COUNT;
	
	RETURN inserted_count + updated_count;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION aspnetuserroles_deletes(p_roleid character varying(50), p_userids text)
RETURNS integer AS $$
BEGIN
	DELETE FROM "AspNetUserRoles" WHERE "RoleId" = p_roleid
	AND "UserId" IN (SELECT UNNEST(string_to_array(p_userids, ',')));
	
	RETURN FOUND;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION AspNetUserRoles_getUserInRole(p_roleid character varying(50), p_userid character varying(50), p_start integer, p_length integer, p_keywords character varying(500), OUT p_count integer)
RETURNS SETOF record AS $$
BEGIN
	IF EXISTS (SELECT 1 FROM pg_tables WHERE tablename = '#Temp') THEN
		EXECUTE 'DROP TABLE #Temp';
	END IF;

	CREATE TEMPORARY TABLE "#Temp" AS (
		SELECT users.*, users.Id AS "UserId", claims."ClaimValue" AS "Name", ROW_NUMBER() OVER (ORDER BY users."UserName") AS "STT", roles."NormalizedName"
		FROM "AspNetUsers" users
		JOIN "AspNetUserRoles" userrole ON userrole."UserId" = users."Id"
		JOIN "AspNetRoles" roles ON roles."Id" = userrole."RoleId"
		LEFT JOIN "AspNetUserClaims" claims ON claims."UserId" = users."Id" AND claims."ClaimType" = 'name'
		WHERE users."IsDeleted" = false
			AND (userrole."RoleId" = p_roleid OR (p_roleid IS NULL OR p_roleid = ''))
			AND (p_userid IS NULL OR userrole."UserId" = p_userid)
			AND (p_keywords IS NULL OR claims."ClaimValue" LIKE '%' || p_keywords || '%' OR users."UserName" LIKE '%' || p_keywords || '%')
	);

	IF p_length > 0 THEN
		RETURN QUERY EXECUTE 'SELECT * FROM "#Temp" ORDER BY "UserName" OFFSET ' || p_start || ' ROWS FETCH NEXT ' || p_length || ' ROWS ONLY';
	ELSE
		RETURN QUERY EXECUTE 'SELECT * FROM "#Temp" ORDER BY "UserName"';
	END IF;

	GET DIAGNOSTICS p_count = ROW_COUNT;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION AspNetUserRoles_getUserNotInRole(p_roleid character varying(50), p_start integer, p_length integer, p_keywords character varying(500), OUT p_count integer)
RETURNS SETOF record AS $$
BEGIN
	IF EXISTS (SELECT 1 FROM pg_tables WHERE tablename = '#Temp') THEN
		EXECUTE 'DROP TABLE #Temp';
	END IF;

	CREATE TEMPORARY TABLE "#Temp" AS (
		SELECT users.*, users."Id" AS "UserId", claims."ClaimValue" AS "Name", ROW_NUMBER() OVER (ORDER BY users."UserName") AS "STT"
		FROM "AspNetUsers" users
		LEFT JOIN "AspNetUserClaims" claims ON claims."UserId" = users."Id" AND claims."ClaimType" = 'name'
		WHERE users."IsDeleted" = false
			AND users."Id" NOT IN (SELECT "UserId" FROM "AspNetUserRoles" WHERE "RoleId" = p_roleid)
			AND (p_keywords IS NULL OR claims."ClaimValue" LIKE '%' || p_keywords || '%' OR users."UserName" LIKE '%' || p_keywords || '%')
	);

	IF p_length > 0 THEN
		RETURN QUERY EXECUTE 'SELECT * FROM "#Temp" ORDER BY "UserName" OFFSET ' || p_start || ' ROWS FETCH NEXT ' || p_length || ' ROWS ONLY';
	ELSE
		RETURN QUERY EXECUTE 'SELECT * FROM "#Temp" ORDER BY "UserName"';
	END IF;

	GET DIAGNOSTICS p_count = ROW_COUNT;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION AspNetUserRoles_inserts(p_roleid character varying(50), p_userids character varying)
RETURNS integer AS $$
BEGIN
	INSERT INTO "AspNetUserRoles"("RoleId", "UserId")
	SELECT p_roleid, unnest(string_to_array(p_userids, ','));

	RETURN FOUND;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION AspNetUsers_Delete(p_id character varying(256))
RETURNS integer AS $$
DECLARE
	result integer := 0;
BEGIN
	-- UPDATE AspNetUsers SET
	-- 	IsDeleted = p_isdeleted
	-- WHERE Id = p_id;
	DELETE FROM "AspNetUsers" WHERE "Id" = p_id;
	result := FOUND;
	IF result > 0 THEN
		DELETE FROM "AspNetUserClaims" WHERE "UserId" = p_id;
	END IF;
	RETURN result;
END;
$$ LANGUAGE plpgsql;

--------------
CREATE OR REPLACE FUNCTION AspNetUsers_GetById(p_id character varying(50))
RETURNS TABLE (
	Id character varying,
	UserName character varying,
	NormalizedUserName character varying,
	Email character varying,
	NormalizedEmail character varying,
	EmailConfirmed boolean,
	PasswordHash character varying,
	SecurityStamp character varying,
	ConcurrencyStamp character varying,
	PhoneNumber character varying,
	PhoneNumberConfirmed boolean,
	TwoFactorEnabled boolean,
	LockoutEnd timestamp without time zone,
	LockoutEnabled boolean,
	AccessFailedCount integer,
	IsDeleted boolean,
	Name character varying
) AS $$
BEGIN
	RETURN QUERY
	SELECT 
		users."Id",
		users."UserName",
		users."NormalizedUserName",
		users."Email",
		users."NormalizedEmail",
		users."EmailConfirmed",
		users."PasswordHash",
		users."SecurityStamp",
		users."ConcurrencyStamp",
		users."PhoneNumber",
		users."PhoneNumberConfirmed",
		users."TwoFactorEnabled",
		users."LockoutEnd",
		users."LockoutEnabled",
		users."AccessFailedCount",
		users."IsDeleted",
		claims."ClaimValue" AS "Name"
	FROM "AspNetUsers" users
	LEFT JOIN "AspNetUserClaims" claims ON claims."UserId" = users."Id" AND claims."ClaimType" = 'name'
	WHERE users."IsDeleted" = FALSE AND users."Id" = p_id;
END;
$$ LANGUAGE plpgsql;

--------------
CREATE OR REPLACE FUNCTION AspNetUsers_GetList(p_start integer, p_length integer, p_keywords character varying(500), OUT p_count integer)
RETURNS TABLE (
	Id character varying,
	UserName character varying,
	NormalizedUserName character varying,
	Email character varying,
	NormalizedEmail character varying,
	EmailConfirmed boolean,
	PasswordHash character varying,
	SecurityStamp character varying,
	ConcurrencyStamp character varying,
	PhoneNumber character varying,
	PhoneNumberConfirmed boolean,
	TwoFactorEnabled boolean,
	LockoutEnd timestamp without time zone,
	LockoutEnabled boolean,
	AccessFailedCount integer,
	IsDeleted boolean,
	Name character varying,
	STT integer
) AS $$
BEGIN
	IF EXISTS (SELECT 1 FROM pg_tables WHERE tablename = '#Temp') THEN
		EXECUTE 'DROP TABLE #Temp';
	END IF;

	CREATE TEMPORARY TABLE #Temp AS
	SELECT
		users."Id",
		users."UserName",
		users."NormalizedUserName",
		users."Email",
		users."NormalizedEmail",
		users."EmailConfirmed",
		users."PasswordHash",
		users."SecurityStamp",
		users."ConcurrencyStamp",
		users."PhoneNumber",
		users."PhoneNumberConfirmed",
		users."TwoFactorEnabled",
		users."LockoutEnd",
		users."LockoutEnabled",
		users."AccessFailedCount",
		users."IsDeleted",
		claims."ClaimValue" AS "Name",
		ROW_NUMBER() OVER (ORDER BY users."UserName") AS STT
	FROM "AspNetUsers" users
	LEFT JOIN "AspNetUserClaims" claims ON claims."UserId" = users."Id" AND claims."ClaimType" = 'name'
	WHERE users."IsDeleted" = FALSE
	AND (COALESCE(p_keywords, '') = '' OR claims."ClaimValue" ILIKE '%' || p_keywords || '%' OR users."UserName" ILIKE '%' || p_keywords || '%');

	IF p_length > 0 THEN
		RETURN QUERY EXECUTE '
		SELECT *
		FROM #Temp
		ORDER BY "UserName"
		OFFSET ' || p_start || ' ROWS FETCH NEXT ' || p_length || ' ROWS ONLY;';
	ELSE
		RETURN QUERY EXECUTE '
		SELECT *
		FROM #Temp
		ORDER BY "UserName";';
	END IF;

	SELECT COUNT(*) INTO p_count FROM #Temp;
END;
$$ LANGUAGE plpgsql;

--------------
CREATE OR REPLACE FUNCTION AspNetUsers_Insert(
	p_id character varying(256),
	p_username character varying(256),
	p_email character varying(256),
	p_passwordhash character varying,
	p_phonenumber character varying(256),
	p_securitystamp character varying,
	p_claims AspNetUserClaimsType
)
RETURNS integer AS $$
DECLARE
	v_result integer := 0;
BEGIN
	INSERT INTO "AspNetUsers" (
		"Id",
		"UserName",
		"NormalizedUserName",
		"Email",
		"PasswordHash",
		"SecurityStamp",
		"PhoneNumber"
	) VALUES (
		p_id,
		p_username,
		UPPER(p_username),
		p_email,
		p_passwordhash,
		p_securitystamp,
		p_phonenumber
	);

	v_result := FOUND_ROWS();

	IF v_result > 0 THEN
		PERFORM aspnetuserclaims_insertupdatebylist(p_claims, p_id);
	END IF;

	RETURN v_result;
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE FUNCTION AspNetUsers_Update(
	p_id character varying(256),
	p_username character varying(256),
	p_email character varying(256),
	p_passwordhash character varying,
	p_phonenumber character varying(256),
	p_claims AspNetUserClaimsType
)
RETURNS integer AS $$
DECLARE
	v_result integer := 0;
BEGIN
	UPDATE "AspNetUsers"
	SET
		"UserName" = p_username,
		"NormalizedUserName" = UPPER(p_username),
		"Email" = p_email,
		"PasswordHash" = COALESCE(p_passwordhash, "PasswordHash"),
		"PhoneNumber" = p_phonenumber
	WHERE
		"Id" = p_id;

	v_result := FOUND_ROWS();

	IF v_result > 0 THEN
		PERFORM aspnetuserclaims_insertupdatebylist(p_claims, p_id);
	END IF;

	RETURN v_result;
END;
$$ LANGUAGE plpgsql;

--------------
CREATE OR REPLACE FUNCTION p_ApiResources_Delete(
	p_id integer
)
RETURNS integer AS $$
DECLARE
	v_rowcount integer;
BEGIN
	DELETE FROM "ApiResources"
	WHERE "Id" = p_id;
	
	GET DIAGNOSTICS v_rowcount = ROW_COUNT;
	
	RETURN v_rowcount;
END;
$$ LANGUAGE plpgsql;

--------------
CREATE OR REPLACE FUNCTION p_ApiResources_GetAll(
	p_keywords NVARCHAR(500),
	p_start INT,
	p_length INT,
	OUT p_count INT
)
RETURNS TABLE (
	Id INT,
	[Name] NVARCHAR,
	[DisplayName] NVARCHAR,
	-- Các cột khác từ bảng ApiResources
	Created DATE
) AS $$
BEGIN
	IF p_length > 0 THEN
		RETURN QUERY
		SELECT *
		FROM "ApiResources"
		WHERE (p_keywords IS NULL OR p_keywords = '' OR "Name" LIKE '%' || p_keywords || '%' OR "DisplayName" LIKE '%' || p_keywords || '%')
		ORDER BY "Created" DESC
		OFFSET p_start LIMIT p_length;
	ELSE
		RETURN QUERY
		SELECT *
		FROM "ApiResources"
		WHERE (p_keywords IS NULL OR p_keywords = '' OR "Name" LIKE '%' || p_keywords || '%' OR "DisplayName" LIKE '%' || p_keywords || '%');
	END IF;
	
	p_count := (
		SELECT COUNT(*)
		FROM "ApiResources"
		WHERE (p_keywords IS NULL OR p_keywords = '' OR "Name" LIKE '%' || p_keywords || '%' OR "DisplayName" LIKE '%' || p_keywords || '%')
	);
END;
$$ LANGUAGE plpgsql;
--------------
CREATE OR REPLACE PROCEDURE p_ApiResources_GetById(
    IN Id INT
)
AS $$
BEGIN
    SELECT *
    FROM ApiResources
    WHERE Id = Id;
    
    IF FOUND THEN
        RETURN;
    END IF;
END $$ LANGUAGE plpgsql;

--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------
--------------


