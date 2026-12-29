using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripDrop.Infrastructure.Migrations
{
    public partial class EnableRealtimeAuthorization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE SCHEMA IF NOT EXISTS private;

CREATE OR REPLACE FUNCTION private.can_access_realtime_topic(topic text)
RETURNS boolean
LANGUAGE plpgsql
STABLE
SECURITY DEFINER
SET search_path = ''
AS $$
DECLARE
    current_user_id uuid := auth.uid();
    target_trip_id uuid;
BEGIN
    IF current_user_id IS NULL OR topic IS NULL THEN
        RETURN false;
    END IF;

    IF topic ~ '^user:[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$' THEN
        RETURN right(topic, 36)::uuid = current_user_id;
    END IF;

    IF topic ~ '^(collab:)?trip:[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$' THEN
        target_trip_id := right(topic, 36)::uuid;

        RETURN EXISTS (
                SELECT 1 FROM public.""Trips"" t
                WHERE t.""Id"" = target_trip_id AND t.""OwnerId"" = current_user_id
            )
            OR EXISTS (
                SELECT 1 FROM public.""TripParticipants"" p
                WHERE p.""TripId"" = target_trip_id AND p.""UserId"" = current_user_id
            );
    END IF;

    RETURN false;
END;
$$;

REVOKE ALL ON FUNCTION private.can_access_realtime_topic(text) FROM PUBLIC;
GRANT USAGE ON SCHEMA private TO authenticated;
GRANT EXECUTE ON FUNCTION private.can_access_realtime_topic(text) TO authenticated;

DROP POLICY IF EXISTS ""tripdrop_realtime_receive"" ON realtime.messages;
CREATE POLICY ""tripdrop_realtime_receive""
ON realtime.messages
FOR SELECT
TO authenticated
USING (
    realtime.messages.extension IN ('broadcast', 'presence')
    AND private.can_access_realtime_topic((SELECT realtime.topic()))
);

DROP POLICY IF EXISTS ""tripdrop_realtime_send"" ON realtime.messages;
CREATE POLICY ""tripdrop_realtime_send""
ON realtime.messages
FOR INSERT
TO authenticated
WITH CHECK (
    realtime.messages.extension IN ('broadcast', 'presence')
    AND (SELECT realtime.topic()) LIKE 'collab:trip:%'
    AND private.can_access_realtime_topic((SELECT realtime.topic()))
);");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP POLICY IF EXISTS ""tripdrop_realtime_send"" ON realtime.messages;
DROP POLICY IF EXISTS ""tripdrop_realtime_receive"" ON realtime.messages;
DROP FUNCTION IF EXISTS private.can_access_realtime_topic(text);");
        }
    }
}
