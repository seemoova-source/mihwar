p = 'java/com/mihwar/app/WheelService.java'
s = open(p, encoding='utf-8').read()

# mic button next to the search field
s = s.replace("""        if (showSearch) root.addView(search, slp);""","""        if (showSearch) root.addView(search, slp);

        if (showSearch) {
            final android.widget.TextView mic = new android.widget.TextView(this);
            mic.setText("🎤");
            mic.setTextSize(20);
            mic.setGravity(Gravity.CENTER);
            FrameLayout.LayoutParams mlp = new FrameLayout.LayoutParams(
                    (int) (56 * getResources().getDisplayMetrics().density),
                    (int) (48 * getResources().getDisplayMetrics().density));
            mlp.gravity = Gravity.BOTTOM | Gravity.START;
            mlp.setMargins(pad, 0, 0, (int) (34 * getResources().getDisplayMetrics().density));
            root.addView(mic, mlp);
            mic.setOnClickListener(new View.OnClickListener() {
                public void onClick(View v) {
                    listen(search);
                }
            });
        }""")

# speech recognition
s = s.replace("""    void hideOverlay() {""","""    android.speech.SpeechRecognizer recognizer;

    void listen(final EditText search) {
        if (checkSelfPermission(android.Manifest.permission.RECORD_AUDIO) != android.content.pm.PackageManager.PERMISSION_GRANTED) {
            android.widget.Toast.makeText(this, "البحث بالصوت محتاج إذن المايك — افتح التطبيق ووافق عليه", android.widget.Toast.LENGTH_LONG).show();
            return;
        }
        try {
            if (recognizer != null) { recognizer.destroy(); recognizer = null; }
            recognizer = android.speech.SpeechRecognizer.createSpeechRecognizer(this);
            recognizer.setRecognitionListener(new android.speech.RecognitionListener() {
                public void onReadyForSpeech(android.os.Bundle b) { }
                public void onBeginningOfSpeech() { }
                public void onRmsChanged(float v) { }
                public void onBufferReceived(byte[] b) { }
                public void onEndOfSpeech() { }
                public void onError(int e) { }
                public void onEvent(int t, android.os.Bundle b) { }
                public void onPartialResults(android.os.Bundle b) { }
                public void onResults(android.os.Bundle b) {
                    java.util.ArrayList<String> r = b.getStringArrayList(android.speech.SpeechRecognizer.RESULTS_RECOGNITION);
                    if (r != null && !r.isEmpty()) {
                        final String text = r.get(0);
                        search.post(new Runnable() {
                            public void run() { search.setText(text); }
                        });
                    }
                }
            });
            Intent ri = new Intent(android.speech.RecognizerIntent.ACTION_RECOGNIZE_SPEECH);
            ri.putExtra(android.speech.RecognizerIntent.EXTRA_LANGUAGE_MODEL,
                    android.speech.RecognizerIntent.LANGUAGE_MODEL_FREE_FORM);
            ri.putExtra(android.speech.RecognizerIntent.EXTRA_LANGUAGE, "ar-EG");
            recognizer.startListening(ri);
        } catch (Exception ignored) { }
    }

    void hideOverlay() {""")
open(p, 'w', encoding='utf-8').write(s)

# manifest: RECORD_AUDIO + queries for speech
p = 'AndroidManifest.xml'
s = open(p, encoding='utf-8').read()
if 'RECORD_AUDIO' not in s:
    s = s.replace('  <uses-permission android:name="android.permission.VIBRATE" />',
                  '  <uses-permission android:name="android.permission.VIBRATE" />\n  <uses-permission android:name="android.permission.RECORD_AUDIO" />')
    s = s.replace('</manifest>', '  <queries><intent><action android:name="android.speech.RecognitionService" /></intent></queries>\n</manifest>')
open(p, 'w', encoding='utf-8').write(s)
print("voice search ok")
