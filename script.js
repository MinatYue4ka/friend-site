const sparkButton = document.querySelector("#sparkButton");
const letterCard = document.querySelector("#letterCard");
const revealItems = document.querySelectorAll(".section, .compliment-card, .reason-item, .word-card");
const tinyNotes = document.querySelectorAll(".tiny-note");
const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
const tinyNotePhraseSets = [
  ["ты важна", "ты чудо", "улыбнись", "ты лучик", "ты особенная"],
  ["ты сияешь", "хорошего дня", "тебе идёт радость", "ты нежность", "свети мягко"],
];

function createSparkle(originX, originY) {
  const sparkle = document.createElement("span");
  const angle = Math.random() * Math.PI * 2;
  const distance = 48 + Math.random() * 92;

  sparkle.className = "sparkle";
  sparkle.style.left = `${originX}px`;
  sparkle.style.top = `${originY}px`;
  sparkle.style.setProperty("--spark-x", `${Math.cos(angle) * distance}px`);
  sparkle.style.setProperty("--spark-y", `${Math.sin(angle) * distance}px`);

  document.body.append(sparkle);
  sparkle.addEventListener("animationend", () => sparkle.remove(), { once: true });
}

function burstSparkles(originX, originY, amount = 22) {
  for (let index = 0; index < amount; index += 1) {
    window.setTimeout(() => createSparkle(originX, originY), index * 18);
  }
}

function createFloatingHeart() {
  if (reduceMotion || document.hidden) {
    return;
  }

  const heart = document.createElement("span");
  heart.className = "floating-heart";
  heart.textContent = Math.random() > 0.5 ? "♡" : "✦";
  heart.style.setProperty("--heart-left", `${6 + Math.random() * 88}vw`);
  heart.style.setProperty("--heart-size", `${18 + Math.random() * 18}px`);
  heart.style.setProperty("--heart-drift", `${-30 + Math.random() * 60}px`);
  heart.style.setProperty("--heart-speed", `${7 + Math.random() * 4}s`);

  document.body.append(heart);
  heart.addEventListener("animationend", () => heart.remove(), { once: true });
}

function getNoteTextElement(note) {
  const existingText = note.querySelector(".tiny-note-text");

  if (existingText) {
    return existingText;
  }

  const textElement = document.createElement("span");
  textElement.className = "tiny-note-text";
  textElement.textContent = note.textContent.trim();
  note.textContent = "";
  note.append(textElement);

  return textElement;
}

function rotateTinyNoteText() {
  if (reduceMotion) {
    return;
  }

  tinyNotes.forEach((note, noteIndex) => {
    const textElement = getNoteTextElement(note);
    const phrases = tinyNotePhraseSets[noteIndex % tinyNotePhraseSets.length];
    let phraseIndex = Math.max(0, phrases.indexOf(textElement.textContent.trim()));

    const changePhrase = () => {
      if (document.hidden) {
        return;
      }

      note.classList.add("is-changing");

      window.setTimeout(() => {
        phraseIndex = (phraseIndex + 1) % phrases.length;
        textElement.textContent = phrases[phraseIndex];
        note.classList.remove("is-changing");
      }, 360);
    };

    window.setTimeout(() => {
      changePhrase();
      window.setInterval(changePhrase, 6200 + noteIndex * 1400);
    }, 2400 + noteIndex * 1300);
  });
}

sparkButton?.addEventListener("click", () => {
  const rect = sparkButton.getBoundingClientRect();
  const centerX = rect.left + rect.width / 2;
  const centerY = rect.top + rect.height / 2;

  burstSparkles(centerX, centerY);
});

letterCard?.addEventListener("click", () => {
  const isOpen = letterCard.classList.toggle("is-open");
  const rect = letterCard.getBoundingClientRect();

  letterCard.setAttribute("aria-expanded", String(isOpen));
  burstSparkles(rect.left + rect.width / 2, rect.top + rect.height / 2, 14);
});

if ("IntersectionObserver" in window && !reduceMotion) {
  const revealObserver = new IntersectionObserver(
    (entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add("is-visible");
          revealObserver.unobserve(entry.target);
        }
      });
    },
    { threshold: 0.16 },
  );

  revealItems.forEach((item) => {
    item.classList.add("reveal-item");
    revealObserver.observe(item);
  });
} else {
  revealItems.forEach((item) => item.classList.add("is-visible"));
}

if (!reduceMotion) {
  rotateTinyNoteText();
  window.setTimeout(createFloatingHeart, 900);
  window.setInterval(createFloatingHeart, 3600);
}
