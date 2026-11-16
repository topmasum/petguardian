using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetGuardian.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SupabaseAuthAndRealtime : Migration
    {
        /// <inheritdoc />
                protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DO $do$
BEGIN
  -- Only on Supabase (plain PostgreSQL used in tests has no 'auth' schema).
  IF EXISTS (SELECT 1 FROM pg_namespace WHERE nspname = 'auth') THEN

    -- 1. A profile can only exist for a real Supabase Auth user.
    ALTER TABLE public.profiles
      ADD CONSTRAINT fk_profiles_auth_users
      FOREIGN KEY (id) REFERENCES auth.users (id) ON DELETE CASCADE;

    -- 2. Automatically create a profile when someone signs up.
    --    SECURITY DEFINER: runs with the function owner's rights, because the
    --    signup happens inside Supabase Auth, not as our API.
    --    search_path = '': every name is fully qualified, so nothing can be hijacked.
    CREATE OR REPLACE FUNCTION public.handle_new_user()
    RETURNS trigger
    LANGUAGE plpgsql
    SECURITY DEFINER
    SET search_path = ''
    AS $fn$
    BEGIN
      INSERT INTO public.profiles
        (id, email, full_name, role, is_active, average_rating, review_count, created_at, updated_at)
      VALUES
        (NEW.id,
         NEW.email,
         LEFT(COALESCE(NEW.raw_user_meta_data ->> 'full_name', ''), 100),
         NULL,                 -- role is chosen later through the onboarding endpoint
         true, 0, 0, now(), now());
      RETURN NEW;
    END;
    $fn$;

    -- Nobody may call this function directly; only the trigger uses it.
    REVOKE EXECUTE ON FUNCTION public.handle_new_user() FROM PUBLIC, anon, authenticated;

    DROP TRIGGER IF EXISTS on_auth_user_created ON auth.users;
    CREATE TRIGGER on_auth_user_created
      AFTER INSERT ON auth.users
      FOR EACH ROW EXECUTE FUNCTION public.handle_new_user();

    -- 3. Read-only policies so Realtime can deliver live updates.
    --    No INSERT/UPDATE/DELETE policies: all writes go through our API.
    CREATE POLICY conversation_participants_select_own
      ON public.conversation_participants
      FOR SELECT TO authenticated
      USING (profile_id = (SELECT auth.uid()));

    CREATE POLICY messages_select_participants
      ON public.messages
      FOR SELECT TO authenticated
      USING (EXISTS (
        SELECT 1 FROM public.conversation_participants cp
        WHERE cp.conversation_id = messages.conversation_id
          AND cp.profile_id = (SELECT auth.uid())));

    CREATE POLICY notifications_select_own
      ON public.notifications
      FOR SELECT TO authenticated
      USING (recipient_id = (SELECT auth.uid()));

  END IF;

  -- Tell Supabase Realtime to broadcast changes to these tables.
  IF EXISTS (SELECT 1 FROM pg_publication WHERE pubname = 'supabase_realtime') THEN
    ALTER PUBLICATION supabase_realtime ADD TABLE public.messages, public.notifications;
  END IF;
END
$do$;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DO $do$
BEGIN
  IF EXISTS (SELECT 1 FROM pg_publication_tables
             WHERE pubname = 'supabase_realtime' AND tablename = 'messages') THEN
    ALTER PUBLICATION supabase_realtime DROP TABLE public.messages, public.notifications;
  END IF;

  IF EXISTS (SELECT 1 FROM pg_namespace WHERE nspname = 'auth') THEN
    DROP TRIGGER IF EXISTS on_auth_user_created ON auth.users;
  END IF;
END
$do$;

DROP POLICY IF EXISTS notifications_select_own ON public.notifications;
DROP POLICY IF EXISTS messages_select_participants ON public.messages;
DROP POLICY IF EXISTS conversation_participants_select_own ON public.conversation_participants;
DROP FUNCTION IF EXISTS public.handle_new_user();
ALTER TABLE public.profiles DROP CONSTRAINT IF EXISTS fk_profiles_auth_users;");
        }
    }
}
