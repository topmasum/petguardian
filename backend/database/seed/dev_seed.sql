-- =====================================================================
-- PetGuardian DEVELOPMENT seed data.  NEVER run this in production.
--
-- Before running: create these users in Supabase Auth (Auto Confirm):
--   owner.rahim@example.com, owner.nadia@example.com,
--   caregiver.karim@example.com, caregiver.sumi@example.com,
--   admin@example.com
-- The signup trigger creates their (empty) profiles; this script fills them.
-- Safe to run more than once.
-- =====================================================================

BEGIN;

-- 1. Roles and profile details -----------------------------------------
UPDATE public.profiles SET role = 'Owner', full_name = 'Rahim Ahmed',
       phone_number = '+8801700000001', city = 'Dhaka', area = 'Badda', updated_at = now()
WHERE email = 'owner.rahim@example.com';

UPDATE public.profiles SET role = 'Owner', full_name = 'Nadia Islam',
       phone_number = '+8801700000002', city = 'Dhaka', area = 'Gulshan', updated_at = now()
WHERE email = 'owner.nadia@example.com';

UPDATE public.profiles SET role = 'Caregiver', full_name = 'Karim Hossain',
       phone_number = '+8801700000003', city = 'Dhaka', area = 'Dhanmondi', updated_at = now()
WHERE email = 'caregiver.karim@example.com';

UPDATE public.profiles SET role = 'Caregiver', full_name = 'Sumaiya Akter',
       phone_number = '+8801700000004', city = 'Dhaka', area = 'Mirpur', updated_at = now()
WHERE email = 'caregiver.sumi@example.com';

UPDATE public.profiles SET role = 'Admin', full_name = 'PetGuardian Admin', updated_at = now()
WHERE email = 'admin@example.com';

-- 2. Caregiver profiles --------------------------------------------------
INSERT INTO public.caregiver_profiles
    (id, bio, years_of_experience, city, area, latitude, longitude, time_zone,
     verification_status, verified_at, created_at, updated_at)
SELECT id, 'Dog lover with 4 years of walking and boarding experience. Comfortable with large breeds.',
       4, 'Dhaka', 'Dhanmondi', 23.7461, 90.3742, 'Asia/Dhaka', 'Approved', now(), now(), now()
FROM public.profiles WHERE email = 'caregiver.karim@example.com'
ON CONFLICT (id) DO NOTHING;

INSERT INTO public.caregiver_profiles
    (id, bio, years_of_experience, city, area, latitude, longitude, time_zone,
     verification_status, created_at, updated_at)
SELECT id, 'Cat and small pet specialist. Offers day care and gentle grooming.',
       2, 'Dhaka', 'Mirpur', 23.8223, 90.3654, 'Asia/Dhaka', 'Pending', now(), now()
FROM public.profiles WHERE email = 'caregiver.sumi@example.com'
ON CONFLICT (id) DO NOTHING;

-- 3. Services (unique per caregiver + service type) ---------------------
INSERT INTO public.caregiver_services
    (id, caregiver_id, service_type, price, price_unit, description, is_active, created_at, updated_at)
SELECT gen_random_uuid(), p.id, s.service_type, s.price, s.price_unit, s.description, true, now(), now()
FROM public.profiles p
JOIN (VALUES
    ('caregiver.karim@example.com', 'DogWalking',  300.00, 'PerHour',  'Walks around Dhanmondi Lake.'),
    ('caregiver.karim@example.com', 'Boarding',   1200.00, 'PerNight', 'Your dog stays at my home with a yard.'),
    ('caregiver.karim@example.com', 'DropInVisit', 400.00, 'PerVisit', 'Feeding and a short play session.'),
    ('caregiver.sumi@example.com',  'DayCare',     800.00, 'PerDay',   'Daytime care for cats and small pets.'),
    ('caregiver.sumi@example.com',  'Grooming',    600.00, 'PerVisit', 'Brushing, nail trimming and bathing.')
) AS s(email, service_type, price, price_unit, description) ON s.email = p.email
ON CONFLICT (caregiver_id, service_type) DO NOTHING;

-- 4. Weekly availability --------------------------------------------------
INSERT INTO public.caregiver_availability
    (id, caregiver_id, day_of_week, start_time, end_time, created_at, updated_at)
SELECT gen_random_uuid(), p.id, a.day_of_week, a.start_time::time, a.end_time::time, now(), now()
FROM public.profiles p
JOIN (VALUES
    ('caregiver.karim@example.com', 'Sunday',    '09:00', '18:00'),
    ('caregiver.karim@example.com', 'Monday',    '09:00', '18:00'),
    ('caregiver.karim@example.com', 'Tuesday',   '09:00', '18:00'),
    ('caregiver.karim@example.com', 'Wednesday', '09:00', '18:00'),
    ('caregiver.karim@example.com', 'Thursday',  '09:00', '18:00'),
    ('caregiver.sumi@example.com',  'Friday',    '10:00', '16:00'),
    ('caregiver.sumi@example.com',  'Saturday',  '10:00', '16:00')
) AS a(email, day_of_week, start_time, end_time) ON a.email = p.email
WHERE NOT EXISTS (
    SELECT 1 FROM public.caregiver_availability x
    WHERE x.caregiver_id = p.id AND x.day_of_week = a.day_of_week);

-- 5. Pets ------------------------------------------------------------------
INSERT INTO public.pets
    (id, owner_id, name, species, breed, sex, date_of_birth, weight_kg,
     is_vaccinated, behavior_notes, created_at, updated_at)
SELECT gen_random_uuid(), p.id, x.name, x.species, x.breed, x.sex, x.dob::date, x.weight,
       x.vaccinated, x.notes, now(), now()
FROM public.profiles p
JOIN (VALUES
    ('owner.rahim@example.com', 'Bruno',  'Dog',  'Labrador Retriever', 'Male',   '2021-05-10', 28.50, true,  'Friendly, pulls on the leash.'),
    ('owner.rahim@example.com', 'Mimi',   'Cat',  'Persian',            'Female', '2022-02-14',  4.20, true,  'Shy with strangers.'),
    ('owner.nadia@example.com', 'Tweety', 'Bird', 'Budgerigar',         'Male',   '2023-08-01',  0.04, false, 'Loves to sing in the morning.')
) AS x(email, name, species, breed, sex, dob, weight, vaccinated, notes) ON x.email = p.email
WHERE NOT EXISTS (
    SELECT 1 FROM public.pets e WHERE e.owner_id = p.id AND e.name = x.name);

-- 6. Bookings, history, reviews, chat, notification ------------------------
DO $$
DECLARE
    v_rahim   uuid;
    v_karim   uuid;
    v_bruno   uuid;
    v_walk    uuid;
    v_done    uuid := gen_random_uuid();
    v_pending uuid := gen_random_uuid();
    v_chat    uuid := gen_random_uuid();
    v_start   timestamptz := ((current_date - 7) + time '10:00') AT TIME ZONE 'Asia/Dhaka';
    v_future  timestamptz := ((current_date + 3) + time '10:00') AT TIME ZONE 'Asia/Dhaka';
BEGIN
    SELECT id INTO v_rahim FROM public.profiles WHERE email = 'owner.rahim@example.com';
    SELECT id INTO v_karim FROM public.profiles WHERE email = 'caregiver.karim@example.com';

    IF v_rahim IS NULL OR v_karim IS NULL THEN
        RAISE EXCEPTION 'Create the test users in Supabase Auth first.';
    END IF;

    IF EXISTS (SELECT 1 FROM public.bookings WHERE owner_id = v_rahim) THEN
        RAISE NOTICE 'Bookings already seeded - skipping.';
        RETURN;
    END IF;

    SELECT id INTO v_bruno FROM public.pets WHERE owner_id = v_rahim AND name = 'Bruno';
    SELECT id INTO v_walk  FROM public.caregiver_services
        WHERE caregiver_id = v_karim AND service_type = 'DogWalking';

    -- A completed 2-hour walk last week
    INSERT INTO public.bookings
        (id, owner_id, caregiver_id, service_id, service_type, unit_price, price_unit, total_amount,
         starts_at, ends_at, status, owner_notes, responded_at, started_at, completed_at,
         created_at, updated_at)
    VALUES
        (v_done, v_rahim, v_karim, v_walk, 'DogWalking', 300, 'PerHour', 600,
         v_start, v_start + interval '2 hours', 'Completed', 'Bruno pulls on the leash.',
         v_start - interval '2 days', v_start, v_start + interval '2 hours',
         v_start - interval '3 days', v_start + interval '2 hours');

    INSERT INTO public.booking_pets (booking_id, pet_id) VALUES (v_done, v_bruno);

    INSERT INTO public.booking_status_history
        (id, booking_id, from_status, to_status, changed_by_id, created_at, updated_at)
    VALUES
        (gen_random_uuid(), v_done, NULL,         'Pending',    v_rahim, v_start - interval '3 days', v_start - interval '3 days'),
        (gen_random_uuid(), v_done, 'Pending',    'Accepted',   v_karim, v_start - interval '2 days', v_start - interval '2 days'),
        (gen_random_uuid(), v_done, 'Accepted',   'InProgress', v_karim, v_start,                     v_start),
        (gen_random_uuid(), v_done, 'InProgress', 'Completed',  v_karim, v_start + interval '2 hours', v_start + interval '2 hours');

    -- Two-way reviews
    INSERT INTO public.reviews
        (id, booking_id, reviewer_id, reviewee_id, rating, comment, is_hidden, created_at, updated_at)
    VALUES
        (gen_random_uuid(), v_done, v_rahim, v_karim, 5, 'Karim was great with Bruno. Highly recommended!', false, now(), now()),
        (gen_random_uuid(), v_done, v_karim, v_rahim, 5, 'Friendly owner with clear instructions.',         false, now(), now());

    UPDATE public.profiles SET average_rating = 5.00, review_count = 1
    WHERE id IN (v_rahim, v_karim);

    -- A pending request for later this week
    INSERT INTO public.bookings
        (id, owner_id, caregiver_id, service_id, service_type, unit_price, price_unit, total_amount,
         starts_at, ends_at, status, owner_notes, created_at, updated_at)
    VALUES
        (v_pending, v_rahim, v_karim, v_walk, 'DogWalking', 300, 'PerHour', 300,
         v_future, v_future + interval '1 hour', 'Pending', 'Morning walk please.', now(), now());

    INSERT INTO public.booking_pets (booking_id, pet_id) VALUES (v_pending, v_bruno);

    INSERT INTO public.booking_status_history
        (id, booking_id, from_status, to_status, changed_by_id, created_at, updated_at)
    VALUES (gen_random_uuid(), v_pending, NULL, 'Pending', v_rahim, now(), now());

    -- A conversation about the completed booking
    INSERT INTO public.conversations (id, booking_id, last_message_at, created_at, updated_at)
    VALUES (v_chat, v_done, v_start - interval '1 day', v_start - interval '2 days', v_start - interval '1 day');

    INSERT INTO public.conversation_participants (conversation_id, profile_id, joined_at, last_read_at)
    VALUES (v_chat, v_rahim, v_start - interval '2 days', v_start - interval '1 day'),
           (v_chat, v_karim, v_start - interval '2 days', v_start - interval '1 day');

    INSERT INTO public.messages (id, conversation_id, sender_id, body, created_at, updated_at)
    VALUES
        (gen_random_uuid(), v_chat, v_rahim, 'Hi Karim, Bruno is very energetic. Is that okay?', v_start - interval '2 days', v_start - interval '2 days'),
        (gen_random_uuid(), v_chat, v_karim, 'No problem at all, I love energetic dogs!',         v_start - interval '1 day',  v_start - interval '1 day');

    -- An unread notification for Karim about the pending request
    INSERT INTO public.notifications
        (id, recipient_id, type, title, body, booking_id, created_at, updated_at)
    VALUES
        (gen_random_uuid(), v_karim, 'BookingRequested', 'New booking request',
         'Rahim Ahmed requested a dog walk for Bruno.', v_pending, now(), now());
END
$$;

COMMIT;
