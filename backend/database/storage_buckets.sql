-- PetGuardian storage buckets. Run once in the Supabase SQL Editor (safe to re-run).
-- The API uploads with the secret key, so no Storage RLS policies are needed:
-- browsers never write to Storage directly.

INSERT INTO storage.buckets (id, name, public, file_size_limit, allowed_mime_types)
VALUES
  -- Avatars and pet photos: PUBLIC (anyone with the link can view)
  ('public-media', 'public-media', true, 5242880,
   ARRAY['image/jpeg', 'image/png', 'image/webp']),
  -- Caregiver verification documents: PRIVATE (only via signed links from the API)
  ('caregiver-documents', 'caregiver-documents', false, 10485760,
   ARRAY['image/jpeg', 'image/png', 'application/pdf'])
ON CONFLICT (id) DO UPDATE
SET public = EXCLUDED.public,
    file_size_limit = EXCLUDED.file_size_limit,
    allowed_mime_types = EXCLUDED.allowed_mime_types;

-- Check
SELECT id, public, file_size_limit, allowed_mime_types FROM storage.buckets;
