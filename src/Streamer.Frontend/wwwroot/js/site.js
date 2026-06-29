document.addEventListener("click", (event) => {
  const button = event.target.closest(".play-command");
  if (!button) {
    return;
  }

  const isPlaying = button.classList.contains("is-playing");
  stopAllSongs();

  if (isPlaying) {
    return;
  }

  setSongPlaying(button, true);
});

function stopAllSongs() {
  document.querySelectorAll(".play-command.is-playing").forEach((button) => {
    setSongPlaying(button, false);
  });
}

function setSongPlaying(button, isPlaying) {
  const row = button.closest(".row-item, .included-track");

  button.classList.toggle("is-playing", isPlaying);
  button.textContent = isPlaying ? "■" : "▶";
  button.title = isPlaying ? "Parar simulacao" : "Simular reproducao";

  if (row) {
    row.classList.toggle("playing-row", isPlaying);
  }
}

document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll(".app-toast").forEach((element) => {
    bootstrap.Toast.getOrCreateInstance(element).show();
  });
});
