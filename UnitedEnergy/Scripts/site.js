(function () {
  "use strict";

  // Smaller header once the page is scrolled. 20px is the height it loses, so no gap can show under it.
  const header = document.querySelector(".site-header");
  const toTop = document.querySelector(".to-top");
  const onScroll = () => {
    header.classList.toggle("small", window.scrollY >= 20);
    toTop.classList.toggle("show", window.scrollY > 400);
  };
  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();
  toTop.addEventListener("click", () => window.scrollTo({ top: 0 }));

  // Mobile menu
  const toggle = document.querySelector(".menu-toggle");
  const nav = document.querySelector(".site-nav");
  const setMenu = (open) => {
    nav.classList.toggle("open", open);
    toggle.setAttribute("aria-expanded", open);
    toggle.textContent = open ? "Close" : "Menu";
  };
  toggle.addEventListener("click", () => setMenu(!nav.classList.contains("open")));

  // Solar and Products sub-menus
  const subButtons = [...nav.querySelectorAll("button[aria-expanded]")];
  const closeSubs = (except) => subButtons.forEach((b) => b !== except && b.setAttribute("aria-expanded", "false"));
  subButtons.forEach((button) => button.addEventListener("click", () => {
    closeSubs(button);
    button.setAttribute("aria-expanded", button.getAttribute("aria-expanded") !== "true");
  }));
  document.addEventListener("click", (e) => { if (!nav.contains(e.target)) closeSubs(); });
  document.addEventListener("keydown", (e) => {
    if (e.key !== "Escape") return;
    const open = subButtons.find((b) => b.getAttribute("aria-expanded") === "true");
    closeSubs();
    if (open) {
      open.focus();
    } else if (nav.classList.contains("open")) {
      setMenu(false);
      toggle.focus();
    }
  });

  // Questions: open and close smoothly, one at a time
  const still = window.matchMedia("(prefers-reduced-motion: reduce)");
  document.querySelectorAll(".faq").forEach((faq) => {
    const items = [...faq.querySelectorAll("details")];
    const running = new Map();
    const isOpen = (item) => item.open && !item.classList.contains("closing");
    const setOpen = (item, open) => {
      const from = item.offsetHeight;
      running.get(item)?.cancel();
      item.open = true;
      item.classList.toggle("closing", !open);
      const border = item.offsetHeight - item.clientHeight;
      const to = open ? item.offsetHeight : item.querySelector("summary").offsetHeight + border;
      const motion = item.animate({ height: [from + "px", to + "px"] }, { duration: still.matches ? 0 : 350, easing: "ease" });
      running.set(item, motion);
      motion.onfinish = () => {
        item.open = open;
        item.classList.remove("closing");
      };
    };
    items.forEach((item) => item.querySelector("summary").addEventListener("click", (e) => {
      e.preventDefault();
      const open = !isOpen(item);
      items.filter((other) => other !== item && isOpen(other)).forEach((other) => setOpen(other, false));
      setOpen(item, open);
    }));
  });

  // System size finder: the smallest size whose average output covers the usage
  document.querySelectorAll(".finder").forEach((finder) => {
    const sizes = JSON.parse(finder.dataset.sizes);
    const range = finder.querySelector("input");
    const link = finder.querySelector(".btn");
    const number = (value) => value.toLocaleString("en-US");
    const cells = finder.classList.contains("wide") ? document.querySelectorAll(".roof .cell") : [];
    const update = () => {
      const usage = Number(range.value);
      const size = sizes.find((s) => (s.low + s.high) / 2 >= usage);
      const name = size ? size.name : finder.dataset.larger;
      cells.forEach((cell, i) => cell.classList.toggle("on", i < (size ? size.panels : cells.length)));
      finder.querySelector("output").textContent = number(usage) + " a month";
      finder.querySelector(".finder-size").textContent = size ? size.name : sizes[sizes.length - 1].name + " +";
      finder.querySelector(".finder-result p").textContent = size
        ? `Makes about ${number(size.low)} to ${number(size.high)} units a month from around ${size.panels} panels.`
        : "You need more than our largest standard size. We will design a system for your site.";
      link.href = finder.dataset.quoteUrl + "?services=Solar%20panels&size=" + encodeURIComponent(name);
    };
    range.addEventListener("input", update);
    update();
  });

  // Brands: cards rise as they scroll into view. On a new type, the ones that do not fit
  // shrink away, the rest slide to their new places, and new ones appear one after another.
  document.querySelectorAll(".brands").forEach((brands) => {
    const list = brands.querySelector(".brand-list");
    const cards = [...list.children];
    const count = brands.querySelector(".brand-count strong");
    const ease = "cubic-bezier(.2, .8, .2, 1)";
    // Measured from the list, so scrolling during the change does not matter
    const place = () => {
      const home = list.getBoundingClientRect();
      return new Map(cards.filter((c) => !c.hidden).map((c) => {
        const at = c.getBoundingClientRect();
        return [c, { left: at.left - home.left, top: at.top - home.top }];
      }));
    };
    let turn = 0;
    brands.classList.add("live");

    const filter = async () => {
      const mine = ++turn;
      const id = brands.querySelector("input:checked").id;
      const fits = (card) => id === "brand-all" || card.dataset.types.split(" ").includes(id.slice("brand-".length));
      const total = cards.filter(fits).length;
      const move = !still.matches;

      // Start from what is on screen now, even in the middle of an earlier change
      const from = place();
      const height = list.offsetHeight;
      [list, ...cards].forEach((el) => el.getAnimations().forEach((a) => a.id === "brands" && a.cancel()));

      const leaving = cards.filter((c) => !c.hidden && !fits(c));
      if (move && leaving.length) {
        await Promise.all(leaving.map((c) => c.animate(
          [{ opacity: 1, transform: "none" }, { opacity: 0, transform: "scale(.88)" }],
          { id: "brands", duration: 190, easing: "ease-in", fill: "forwards" }).finished)).catch(() => {});
        if (mine !== turn) return;
      }
      count.textContent = total;
      cards.forEach((c) => {
        c.hidden = !fits(c);
        c.getAnimations().forEach((a) => a.id === "brands" && a.cancel());
      });
      if (!move) return;

      list.animate([{ height: height + "px" }, { height: list.offsetHeight + "px" }], { id: "brands", duration: 480, easing: ease });
      let next = 0;
      place().forEach((to, card) => {
        const old = from.get(card);
        if (old) {
          const x = old.left - to.left, y = old.top - to.top;
          if (x || y) card.animate([{ transform: `translate(${x}px, ${y}px)` }, { transform: "none" }], { id: "brands", duration: 480, easing: ease });
        } else {
          card.animate([{ opacity: 0, transform: "translateY(26px) scale(.94)" }, { opacity: 1, transform: "none" }],
            { id: "brands", duration: 420, delay: 60 + Math.min(next++, 10) * 40, easing: ease, fill: "backwards" });
        }
      });
    };
    brands.querySelector("fieldset").addEventListener("change", filter);

    if (still.matches) return;
    const seen = new IntersectionObserver((entries) => entries.filter((e) => e.isIntersecting).forEach((e, i) => {
      seen.unobserve(e.target);
      if (turn) return;
      e.target.animate([{ opacity: 0, transform: "translateY(44px)" }, { opacity: 1, transform: "none" }],
        { id: "brands", duration: 600, delay: i * 80, easing: ease, fill: "backwards" });
    }));
    cards.forEach((c) => seen.observe(c));
  });

  // Voltage check: the answer for the reading, in the colour of its band
  const volts = document.querySelector(".volts");
  if (volts) {
    const bands = JSON.parse(volts.dataset.bands);
    const range = volts.querySelector("input");
    const tick = volts.querySelector(".ticks .icon").outerHTML;
    let shown = null;
    const update = () => {
      const reading = Number(range.value);
      const band = bands.find((b) => reading <= b.UpTo);
      volts.querySelector("output").textContent = reading + " V";
      range.setAttribute("aria-valuetext", reading + " volts, " + band.Title);
      volts.querySelector(".btn").href = volts.dataset.quoteUrl + "?services=Solar%20panels&voltage=" + reading;
      if (band === shown) return;
      shown = band;
      volts.dataset.level = band.Level;
      volts.querySelector(".volts-level").textContent = band.Title;
      volts.querySelector("[data-volts-text]").textContent = band.Text;
      volts.querySelector(".ticks").innerHTML = band.Suits.map((item) => `<li>${tick} <span>${item}</span></li>`).join("");
    };
    range.addEventListener("input", update);
    update();
  }

  // Breaker and wire for a system size. The server works out how far each wire can go.
  const gauge = document.querySelector(".gauge");
  if (gauge) {
    const systems = JSON.parse(gauge.dataset.systems);
    const range = gauge.querySelector("[type=range]");
    const show = (name, text) => { gauge.querySelector(`[data-wire=${name}]`).textContent = text; };
    const update = () => {
      const system = systems.find((s) => s.Name === gauge.querySelector("[type=radio]:checked").value);
      const metres = Number(range.value);
      const cable = system.Cables.find((c) => c.UpTo >= metres);
      gauge.querySelector("output").textContent = metres + " metres";
      show("breaker", system.Breaker + " A");
      show("cable", cable ? cable.Name : "Ask us");
      show("supply", (system.ThreePhase ? "Three phase, about " : "Single phase, about ") + system.Amps + " A" + (system.ThreePhase ? " in each phase" : ""));
      show("panels", system.Strings === 1
        ? "1 row of panels, with a 20 A DC breaker and 6 mm² solar cable"
        : system.Strings + " rows of panels, each with a 20 A DC breaker and 6 mm² solar cable");
      show("battery", system.BatteryBreaker
        ? system.BatteryBreaker + " A DC breaker, wire as the inverter manual says"
        : "This size usually has a high-voltage battery, so the maker sets the breaker and wire");
    };
    gauge.addEventListener("input", update);
    update();
  }

  // Buy Your System: keep the summary in step with the choices
  const builder = document.querySelector("#builder");
  if (builder) {
    const panels = JSON.parse(builder.dataset.panels);
    const array = builder.querySelector("[data-array]");
    const update = () => {
      const data = new FormData(builder);
      array.innerHTML = "<i></i>".repeat(panels[data.get("Size")] || 0);
      builder.querySelectorAll("[data-summary]").forEach((cell) => {
        cell.textContent = data.getAll(cell.dataset.summary).filter(Boolean).join(", ") || cell.dataset.empty;
      });
      const warranty = builder.querySelector("[name=Panel]:checked").dataset.warranty;
      builder.querySelectorAll("[data-warranty-text]").forEach((cell) => { cell.textContent = warranty; });
    };
    builder.addEventListener("input", update);
    builder.querySelectorAll("[data-step]").forEach((button) => button.addEventListener("click", () => {
      const quantity = builder.querySelector("#Quantity");
      button.dataset.step > 0 ? quantity.stepUp() : quantity.stepDown();
      update();
    }));
    update();
  }

  // Groups where at least one box must be ticked
  document.querySelectorAll("[data-require-one]").forEach((group) => {
    const boxes = [...group.querySelectorAll("input")];
    const check = () => boxes[0].setCustomValidity(boxes.some((b) => b.checked) ? "" : group.dataset.requireOne);
    group.addEventListener("change", check);
    check();
  });

  // Forms: stop double submits, and bring the first error into view after a failed one
  document.querySelectorAll('form[method="post"]').forEach((form) => {
    form.addEventListener("submit", () => {
      const button = form.querySelector('[type="submit"]');
      button.disabled = true;
      button.textContent = "Sending…";
    });
  });
  window.addEventListener("pageshow", (e) => { if (e.persisted) location.reload(); });

  const summary = document.querySelector(".validation-summary-errors");
  const field = document.querySelector(".input-validation-error, .field-validation-error");
  if (summary) {
    summary.scrollIntoView({ block: "center" });
  } else if (field) {
    field.focus({ preventScroll: true });
    field.scrollIntoView({ block: "center" });
  }
})();
