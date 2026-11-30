#include <Arduino.h>

const int VRX = 34;
const int VRY = 35;
const int SW = 27;
const int PAUSE_BTN = 26;          // push button: one leg to GPIO26, other leg to GND

const int SEND_INTERVAL_MS = 20;
const int DEBOUNCE_MS = 30;        // the reading must stay the same this long to count

// Debounce state for the pause button
int pauseStable = 0;               // the debounced value we send (1 = pressed)
int pauseLastRaw = 0;              // the raw reading from the previous loop
unsigned long pauseChangedAt = 0;  // when the raw reading last changed

void setup() {
    Serial.begin(115200);
    pinMode(SW, INPUT_PULLUP);
    pinMode(PAUSE_BTN, INPUT_PULLUP);
}

void loop() {
    int x = analogRead(VRX);
    int y = analogRead(VRY);
    int button = !digitalRead(SW);

    // Debounce: a mechanical button "bounces" (flickers 0/1) for a few ms when pressed.
    // Only accept the new value once it has stayed the same for DEBOUNCE_MS.
    int pauseRaw = !digitalRead(PAUSE_BTN);
    if (pauseRaw != pauseLastRaw) {
        pauseChangedAt = millis();
        pauseLastRaw = pauseRaw;
    }
    if (millis() - pauseChangedAt >= DEBOUNCE_MS) {
        pauseStable = pauseRaw;
    }

    // Packet: X,Y,Button,Pause
    Serial.printf("%d,%d,%d,%d\n", x, y, button, pauseStable);
    delay(SEND_INTERVAL_MS);
}
