const el = id => document.getElementById(id);
let request = 0;

async function query(path, body, render) {
  const id = ++request;
  try {
    const response = await fetch(path, body === null ? {} : {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    const data = await response.json().catch(() => null);
    if (id !== request) return;
    if (!response.ok) throw new Error(data?.error ?? 'Check the input values.');
    el('error').textContent = '';
    render(data);
  } catch (error) {
    if (id === request) el('error').textContent = error.message;
  }
}

const samples = {
  'Transfer': 'مبلغ ۲۵۰٬۰۰۰ تومان از بانک نمونه واریز شد. کد پیگیری ۰۰۴۲',
  'Arabic digits': 'واریز ١٢٣٤٥ ريال از بانك آزمایشی، شماره مرجع ٠١٢٣',
  'Two amounts': 'پرداخت ۵۰۰ تومان و کارمزد ۲۰۰ ریال'
};
const message = el('message');
function parse() {
  const text = message.value;
  el('length').textContent = text.length + ' / 500';
  el('results').replaceChildren();
  el('status').textContent = '';
  el('count').textContent = '';
  query('/parse', { text }, result => {
    el('count').textContent = result.entities.length + ' matches';
    for (const entity of result.entities) {
      const row = document.createElement('button');
      row.className = 'entity';
      const end = entity.start + entity.length;
      for (const [tag, value] of [
        ['strong', entity.kind], ['small', 'UTF-16  [' + entity.start + ', ' + end + ')'],
        ['b', entity.value], ['span', text.slice(entity.start, end)]
      ]) {
        const part = document.createElement(tag);
        part.dir = 'auto';
        part.textContent = value;
        row.append(part);
      }
      row.onclick = () => {
        message.focus();
        message.setSelectionRange(entity.start, end);
      };
      el('results').append(row);
    }
    el('status').textContent = result.ambiguous ? 'Multiple values found. Review each match.'
      : result.entities.length ? 'Select a field to highlight its source.' : 'No supported fields found.';
  });
}
for (const [label, value] of Object.entries(samples)) {
  const button = document.createElement('button');
  button.textContent = label;
  button.onclick = () => {
    message.value = value;
    for (const item of el('examples').children) item.setAttribute('aria-pressed', item === button);
    parse();
  };
  el('examples').append(button);
}
message.oninput = () => {
  for (const item of el('examples').children) item.setAttribute('aria-pressed', 'false');
  el('length').textContent = message.value.length + ' / 500';
  ++request;
  el('results').replaceChildren();
  for (const id of ['count', 'status', 'error']) el(id).textContent = '';
};
el('parse').onclick = parse;
el('examples').firstChild.click();
