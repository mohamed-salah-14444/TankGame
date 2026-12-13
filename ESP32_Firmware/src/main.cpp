#include <Arduino.h>

const int VRX = 34;
const int VRY = 35;
const int SW = 27;
const int PAUSE_BTN = 26;

const int SEND_INTERVAL_MS = 20;
const int DEBOUNCE_MS = 30;

int pauseStable = 0;
int pauseLastRaw = 0;
unsigned long pauseChangedAt = 0;

void setup() {
    Serial.begin(115200);
    pinMode(SW, INPUT_PULLUP);
    pinMode(PAUSE_BTN, INPUT_PULLUP);
}

void loop() {
    int x = analogRead(VRX);
    int y = analogRead(VRY);
    int button = !digitalRead(SW);

    int pauseRaw = !digitalRead(PAUSE_BTN);
    if (pauseRaw != pauseLastRaw) {
        pauseChangedAt = millis();
        pauseLastRaw = pauseRaw;
    }
    if (millis() - pauseChangedAt >= DEBOUNCE_MS) {
        pauseStable = pauseRaw;
    }

    Serial.printf("%d,%d,%d,%d\n", x, y, button, pauseStable);
    delay(SEND_INTERVAL_MS);
}
