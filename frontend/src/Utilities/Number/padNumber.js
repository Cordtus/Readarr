function padNumber(input, width, paddingCharacter = 0) {
  if (input == null) {
    return '';
  }

  input = `${input}`;
  return input.length >= width ? input : paddingCharacter.repeat(width - input.length) + input;
}

export default padNumber;
